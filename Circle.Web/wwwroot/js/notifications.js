
$("#notificationMenu").on("click", function () {

  $.get("/Notification/GetNotifications", function (html) {

    $("#notificationSection").html(html);

  });

});


// go into notification target post
$(document).on(
  "click",
  ".notification-item",
  async function () {

    const notificationId =
      $(this).data("notification-id");

    const postId =
      $(this).data("post-id");

    const item = $(this);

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

    // open post
    $.get("/Post/GetPostDetails", { postId }, function (res) {
      //console.log("RES:", res);

      const modal = $("#postDetailsModal");

      modal.find(".modal-body").html(res.html);
      modal.find(".modal-title").text(res.userFullName);

      new bootstrap.Modal(modal[0]).show();
    });
  });