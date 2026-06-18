
$("#notificationMenu").on("click", function () {

  $.get("/Notification/GetNotifications", function (html) {

    $("#notificationSection").html(html);

  });

});



// mark as read
$(document).on(
  "click",
  ".mark-read-btn",
  async function (e) {

    e.stopPropagation(); //Without it, clicking the icon would also trigger the parent .notification-item click event and open the post.

    const item =
      $(this).closest(".notification-item");

    const notificationId =
      item.data("notification-id");

    if (!item.hasClass("unread"))
      return;

    await $.post(
      "/Notification/MarkAsRead",
      { notificationId });

    item.removeClass("unread");

    let count =
      parseInt($("#notificationCount").text()) || 0;
      // console.log("count before : ",count)
    count--;
    // console.log("count After : ", count)

    if (count <= 0)
      $("#notificationCount").hide();
    else
      $("#notificationCount").text(count);
  });



// go into notification target post and mark as read if unread
$(document).on(
  "click",
  ".notification-item",
  async function () {

    const notificationId =
      $(this).data("notification-id");

    const senderId = $(this).data("sender-id");

    const postId =
      $(this).data("post-id");

    const storyId =
      $(this).data("story-id");

    const type = $(this).data("type");
    // console.log(type)
    const item = $(this);


    // if type send friend redirect into friend index page then return and do noting  
    if (type === "FriendRequest") {
      await $.post("/Notification/MarkAsRead", {
        notificationId
      });

      window.location.href = "/Friends/Index";
      return;
    }


    // mark as read if unread
    if (item.hasClass("unread")) {
      await $.post(
        "/Notification/MarkAsRead",
        { notificationId });

      item.removeClass("unread");

      let count =
        parseInt($("#notificationCount").text()) || 0;

      if (count > 0)
        $("#notificationCount").text(count - 1);
    }


    if (type === "Story") {

      // =================================
      //  Show All User Stories images
      // =================================
    
      $.ajax({
        url: "/Story/GetUserStories",
        type: "GET",
        data: { userId: senderId },

        success: function (html) {

          // inject into modal
          $("#allStoriesModal .modal-body").html(html);

          // show modal manually
          const modal = new bootstrap.Modal(document.getElementById("allStoriesModal"));
          modal.show();

          // display user full name 
          //const userFullName = $("#storyCarousel").data("user-fullname");
          const userFullName = $("#storyCarousel").attr("data-user-fullname");
          //      .attr() always reads fresh from DOM

          $("#exampleModalLabel").text(userFullName)



          // auto play
          $('#storyCarousel').carousel({
            interval: 3000
          });

          // pause on hover
          $('#storyCarousel').hover(
            () => $('#storyCarousel').carousel('pause'),
            () => $('#storyCarousel').carousel('cycle')
          );

        },

        error: function () {
          console.log("Error loading stories");
        }
      });

      return;
    }

  
    // open post
    $.get("/Post/GetPostDetails", { postId }, function (res) {

      const modal = $("#postDetailsModal");

      modal.find(".modal-body").html(res.html);
      modal.find(".modal-title").text(res.userFullName);

      new bootstrap.Modal(modal[0]).show();
    });
  });