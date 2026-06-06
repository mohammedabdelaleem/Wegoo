
$(document).on("click", ".follow-btn, .following-btn", function () {

    const btn = $(this);
    btn.prop("disabled", true);

    $.ajax({
        url: "/Follow/ToggleFollow",
        type: "POST",
        headers: {
            RequestVerificationToken:
                $('input[name="__RequestVerificationToken"]').val()
        },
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
        },

        complete: function () {
            btn.prop("disabled", false);
        }
    });
});