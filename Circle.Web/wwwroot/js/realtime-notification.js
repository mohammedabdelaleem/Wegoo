

// fetching the counter for unread notifications
$.ajax({
    url: "/Notification/GetUnReadNotifications",
    type: "GET",
    success: function (count) {
        // console.log(count)
        $("#notificationCount").html(count);

    }
});

// define connection
var connection = new signalR.HubConnectionBuilder()
    .withUrl("/notificationHub")/*.withAutomaticReconnect()*/
    .build(); // we say only "/chat" we on the same project , if not make the complete url ==> "https://localhost:5568/chat"


//  start connection
connection.start(); // negotiate between client and server and choose the best technique for connection


// ##### Callbacks ####
// define a callback function
// when [newmessage] event happens ==> execute this call back function
connection.on("newNotification", function (notification) {
     // console.log(notification)
  let icon = "fa-bell";
  let iconClass = "default";

  switch (notification.type) {

    case "NewPost":
      icon = "fa-share";
      iconClass = "post";
      break;

    case "Like":
      icon = "fa-heart";
      iconClass = "like";
      break;

    case "Favourite":
      icon = "fa-bookmark";
      iconClass = "favourite";
      break;

    case "AddComment":
      icon = "fa-comment";
      iconClass = "comment";
      break;

    case "FriendRequest":
      icon = "fa-user-plus";
      iconClass = "friend";
      break;

    case "FriendShipApproved":
      icon = "fa-user-check";
      iconClass = "approved";
      break;

    case "FriendShipRejection":
      icon = "fa-user-xmark";
      iconClass = "rejected";
      break;

    case "Story":
      icon = "fa-bolt-lightning";
      iconClass = "story";
      break;
  }

  const createdAt = new Date(notification.createAt);

    const html = `
        <div class="notification-item unread"
         data-notification-id="${notification.id}"
             data-post-id="${notification.postId}"
             data-story-id="${notification.storyId}"
             data-sender-id="${notification.senderId}" 
             data-type="${notification.type}"
        >

        <img src="/Uploads/Users/${notification.senderImageName}"
        class="notification-avatar" />

        <div class="notification-content">

        <div class="notification-message">
        <strong>${notification.senderFullName}</strong>
        ${notification.message}
        </div>

        <div class="notification-time post-time" data-time="${createdAt.toISOString()}">
        just now
        </div>

        </div>

        <div class="notification-icon ${iconClass}">
                <i class="fa-solid ${icon}"></i>
            </div>

        </div>`;
    // console.log(notification.unReadNotificationCount)
    $("#notificationCount").html(notification.unReadNotificationCount);
    $("#notificationSection").prepend(html);

});


        // ##### Consumers Functions ####
        // define the funciton which consume [SendMessage()] service

        // function send(){
        // connection.invoke("SendMessage",name,$("#txt").val())
        // }

