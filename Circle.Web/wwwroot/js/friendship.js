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


$(document).on("click", ".accept-btn, .reject-btn", function () {

  const button = $(this);

  const requestId = button.data("requestid");

  const isAccept =
    button.hasClass("accept-btn");

  const newStatus =
    isAccept ? "Accepted" : "Rejected";

  const card =
    button.closest(".friend-card");


  $.ajax({

    url: "/Friends/ManageFriendshipRequest",

    type: "POST",

    data: {
      requestId: requestId,
      newStatus: newStatus
    },

    success: function () {

      // ACCEPTED
      if (isAccept) {

        // todo: update pending into friends and add hide button for removing the request card 
        card.fadeOut(300, function () {
          $(this).remove();
        });
      }

      // REJECTED
      else {

        card.fadeOut(300, function () {
          $(this).remove();
        });
      }
    },

    error: function () {

      Swal.fire({
        icon: "error",
        title: "Oops...",
        text: "Something went wrong!"
      });
    }
  });

});



$(document).on("click", ".remove-friend", function () {

  const button = $(this);

  const friendId = button.data("friendid");

  $.ajax({

    url: "/Friends/RemoveFriend",

    type: "POST",

    data: {
      friendId: friendId
    },

    success: function () {

      const card = button.closest(".friend-card");

      card.fadeOut(300, function () {
        $(this).remove();
      });
    },

    error: function () {

      Swal.fire({
        icon: "error",
        title: "Error",
        text: "Something went wrong"
      });
    }
  });
});