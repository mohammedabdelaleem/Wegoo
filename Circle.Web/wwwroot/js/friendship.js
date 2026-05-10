$(document).on("click", ".follow-btn", function () {

  const button = $(this);
  const reciverId = button.data("userid");

  const token = $('input[name="__RequestVerificationToken"]').val();

  button.prop("disabled", true);

  $.ajax({
    url: "/Friends/SendFriendRequest",
    type: "POST",
    data: {
      reciverId: reciverId,
      __RequestVerificationToken: token
    },

    success: function () {

      button
        .text("Pending")
        .removeClass("follow-btn")
        .addClass("pending-btn")
        .prop("disabled", true);
    },

    error: function () {

      button.prop("disabled", false);

      Swal.fire({
        icon: "error",
        title: "Oops...",
        text: "Something went wrong!"
      });
    }
  });
});