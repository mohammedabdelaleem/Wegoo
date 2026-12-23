# Wegoo — Notification Flow (SignalR)

This document explains how Wegoo stores notifications and delivers them to the browser in real time. It is based on:

- `Wegoo.Infrastructure/Hubs/NotificationsHub.cs`
- `Wegoo.Infrastructure/Services/NotificationService.cs`
- `Wegoo.Infrastructure/Services/AnnouncementService.cs`
- `Circle.Web/Controllers/NotificationController.cs`, plus the call sites in `PostController`, `CommentController`, `FriendsController` and `StoryController`
- `Circle.Web/wwwroot/js/realtime-notification.js` and `notifications.js`
- `Wegoo.Utilities/Abstractions/Consts/SharedData.cs` (`NotificationTypes`)

---

## 1. Design in one paragraph

Every notification is **saved first** as a row in `Notifications`, then **pushed** over SignalR to the recipient's connections with the client event `newNotification`. The browser prepends the new item to the menu and updates the unread badge. When the page loads, the badge and list are read from the database over plain AJAX, so a notification sent while the user was offline still appears. SignalR only makes delivery immediate for users who are connected.

---

## 2. Components

| Component | Role |
|---|---|
| `NotificationsHub` (`/notificationHub`) | An empty hub (`OnConnectedAsync` and `OnDisconnectedAsync` only call the base). It defines no client-callable methods. All messages are sent from the server through `IHubContext<NotificationsHub>` |
| `NotificationService` | Persists notifications, counts unread items, pushes `newNotification`, generates messages and marks items as read |
| `AnnouncementService` | Admin announcements. Saves one `Notification` per recipient (type `Announcement`) in batches and pushes `newNotification` to each recipient |
| `NotificationController` | `GET /Notification/GetUnReadNotifications` (badge count, JSON), `GET /Notification/GetNotifications` (the `_Notifications` partial), `POST /Notification/MarkAsRead` |
| `realtime-notification.js` | Loads the unread count, builds the hub connection, starts it, and handles `newNotification` |
| `notifications.js` | Loads the list when the bell is clicked, marks items read, and opens the target post (`/Post/GetPostDetails`), story (`/Story/GetUserStories`) or the Friends page |

### Recipient targeting

The server calls `Clients.User(recipientId)`. SignalR's default user id provider maps a connection to the `NameIdentifier` claim of the authenticated cookie principal, which is the Identity user id. So:

- A user who has several tabs open receives the event in each tab.
- No groups are used. Friends-wide notifications loop over the friend ids and send to each one.

---

## 3. Notification types

Defined in `NotificationTypes` (`SharedData.cs`). The messages come from `NotificationService.GenerateMessage`.

| Type | Trigger (call site) | Recipient | Message |
|---|---|---|---|
| `NewPost` | `PostController.CreatePost` | Every friend of the author (`SendNotificationIntoFriendsAsync`) | "Added New Post" |
| `Story` | `StoryController.CreateStory` | Every friend of the author | "Added New Story" |
| `Like` | `PostController.TogglePostLike`, only when a like is added | The post author (not sent for your own post) | "Liked Your Post" |
| `Favourite` | `PostController.TogglePostFavourite`, only when a favourite is added | The post author (not sent for your own post) | "Favourite Your Post" |
| `AddComment` | `CommentController.AddComment` | The post author (not sent for your own post) | "Added New Comment On Your Post" |
| `FriendRequest` | `FriendsController.SendFriendRequest` | The request receiver | "Sent Friend Request" |
| `FriendRequest`, with the approval message | `FriendsController.ManageFriendshipRequest` with status `Accepted` | The original sender | "Accepted Your Friendship" |
| `Announcement` | Admin > Announcements (`AnnouncementService`) | Everyone, or the members of one role | Admin-written text |

Notes from the code:

- `FriendShipApproved` and `FriendShipRejection` exist as constants, and the client has icons for them. The accept path currently sends type `FriendRequest` with the approval message, and **rejecting a request sends no notification**.
- The client `switch` has no case for `Announcement`, so it falls back to the default bell icon.

---

## 4. Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Persisted: service inserts Notification (IsRead = false)
    Persisted --> Pushed: Clients.User(id).SendAsync("newNotification")
    Pushed --> Displayed: recipient connected, item prepended + badge updated
    Pushed --> Stored: recipient offline, nothing received
    Stored --> Displayed: next page load (GetUnReadNotifications / GetNotifications)
    Displayed --> Read: user clicks the item or its mark-read button (POST MarkAsRead)
    Read --> [*]
```

---

## 5. Sequence: a single recipient (like, favourite, comment, friend request)

```mermaid
sequenceDiagram
    autonumber
    participant A as Actor's browser
    participant C as Controller (e.g. PostController)
    participant NS as NotificationService
    participant DB as SQL Server
    participant HC as IHubContext (NotificationsHub)
    participant R as Recipient's browser(s)

    A->>C: AJAX POST (e.g. TogglePostLike)
    C->>C: perform the action (save the Like)
    C->>NS: SendNotificationAsync(NotificationDto)
    NS->>DB: INSERT Notifications
    NS->>DB: COUNT unread for the recipient
    NS->>HC: Clients.User(RecieverId).SendAsync("newNotification", dto)
    HC-->>R: newNotification { id, type, message, senderFullName, senderImageName, postId, storyId, createAt, unReadNotificationCount }
    R->>R: prepend item to #notificationSection, set #notificationCount
    C-->>A: JSON / partial result
```

## 6. Sequence: fan-out to friends (new post, new story)

```mermaid
sequenceDiagram
    autonumber
    participant C as PostController / StoryController
    participant NS as NotificationService
    participant FS as FriendshipService
    participant DB as SQL Server
    participant HC as IHubContext (NotificationsHub)
    participant F as Each friend's browser

    C->>NS: SendNotificationIntoFriendsAsync(authorId, dto)
    NS->>FS: GetFriendsIds(authorId)
    FS->>DB: SELECT friend ids
    NS->>DB: INSERT one Notification per friend (single SaveChanges)
    NS->>DB: GROUP BY RecieverId, COUNT unread
    par for every friend
        NS->>HC: Clients.User(friendId).SendAsync("newNotification", dto)
        HC-->>F: newNotification
    end
```

The pushes run concurrently (`Task.WhenAll`), and each recipient gets its own notification id and unread count.

## 7. Sequence: page load and reading

```mermaid
sequenceDiagram
    autonumber
    participant B as Browser
    participant NC as NotificationController
    participant NS as NotificationService
    participant DB as SQL Server
    participant HUB as /notificationHub

    B->>NC: GET /Notification/GetUnReadNotifications
    NC->>NS: GetUnReadNotificationCountAsync(userId)
    NS->>DB: COUNT(*) WHERE RecieverId = me AND IsRead = 0
    NC-->>B: count, shown in #notificationCount
    B->>HUB: connection.start() (negotiate, then WebSocket or fallback)
    B->>NC: GET /Notification/GetNotifications (bell clicked)
    NC-->>B: _Notifications partial (unread first, newest first)
    B->>NC: POST /Notification/MarkAsRead { notificationId }
    NC->>NS: MarkAsReadAsync(id)
    NS->>DB: UPDATE IsRead = 1
    B->>B: open the post modal, story carousel or Friends page
```

---

## 8. Client connection details

From `realtime-notification.js`:

```js
var connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub")/*.withAutomaticReconnect()*/
    .build();
connection.start();
connection.on("newNotification", function (notification) { /* render */ });
```

- **Automatic reconnection is not enabled.** After a dropped connection the page receives no more live events until it is reloaded. Notifications saved in the meantime are still shown on the next load.
- `connection.start()` has no error handling or retry.

---

## 9. Delivery guarantees

- Persistence happens **before** the push, so a database failure stops the push. A failed push (recipient offline) does not lose the notification.
- SignalR delivery is best-effort and not acknowledged. There is no retry or outbox. The source of truth is the `Notifications` table.
- No de-duplication. The `Notification` class has a `todo` comment about making notifications distinct by post, user and type. Liking, unliking and liking again creates a new notification each time a like is added.

---

## 10. Verification status

| Check | Status |
|---|---|
| Notifications persisted for likes, comments, favourites, new posts, stories and friend requests | Verified during demo seeding: 592 new rows (Like 324, AddComment 74, Favourite 28, NewPost 105, Story 32; FriendRequest rows for requests and acceptances) |
| Unread badge in the header | Verified in screenshots |
| Live delivery to a second connected browser | **Not tested.** The demo verification did not run two concurrent browser sessions |
| Announcements | **Not executed.** Authorization only |
