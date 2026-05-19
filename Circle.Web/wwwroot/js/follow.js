$(document).on("click", ".follow-btn", function () {

  const btn = $(this);

  $.ajax({
    url: "/Follow/ToggleFollow",
    type: "POST",
    data: {
      followingId: btn.data("userid")
    },

    success: function (response) {

      if (response.isFollowing) {

        btn
          .removeClass("follow-btn")
          .addClass("following-btn")
          .text("Following");
      }
      else {

        btn
          .removeClass("following-btn")
          .addClass("follow-btn")
          .text("Follow");
      }
    }
  });
});