
function refreshPostModal(postId) {
    $.get("/Post/GetPostDetails", { postId }, function (res) {
        $("#postDetailsContent").find(".modal-body").html(res.html);
        $("#postDetailsContent").find(".modal-title").text(res.userFullName);
    });
}

// toggle like
$(document).on("submit", ".like-form", function (eo) {

    eo.preventDefault(); //stop refresh

    let form = $(this);
    let postId = form.find("input[name='PostId']").val();

    $.ajax({
        url: '/Post/TogglePostLike',
        type: "POST",
        data: {
            PostId: postId,
            __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
        },
        success: function (data) {

            //  update ONLY this post
            $("#like-section-" + postId).html(data);
            //console.log(data)

            // 🔥 update modal
            if ($("#postDetailsModal").hasClass("show")) {
                refreshPostModal(postId);
            }
        },
        error: function () {
            alert("Error occurred");
        }
    });

});


///////////////////////////////////////comment///////////////////////////////////////////////////////

// submit comment
$(document).on("submit", ".comment-form", function (eo) {
    eo.preventDefault();

    let form = $(this);
    let postId = form.find("input[name='PostId']").val();
    let content = form.find("textarea").val().trim();
    if (!content) return;

    let submitBtn = form.find(".comment-btn");
    submitBtn.prop("disabled", true);

    $.post("/Comment/AddComment", form.serialize(), function (result) {
        let container = $("#comments-container-" + postId);
        let commentsList = container.find(".comments-list");

        // if .no-comments exists, remove it
        container.find(".no-comments").remove();

        // append new comment
        commentsList.append(result);

        // limit to 3 comments visible
        let comments = commentsList.find(".single-comment");

        if (comments.length > 3) {

            let header = container.find(".comments-header");
            let viewToggle = header.find(".view-toggle");

            if (viewToggle.length === 0) {
                header.append(`
            <div class="view-toggle text-muted mb-1"
                 data-postid="${postId}"
                 style="cursor:pointer;">
                View all comments
            </div>
        `);
            } else {
                viewToggle.show();
            }
        }

        //  THEN limit visible comments
        if (comments.length > 3) {
            comments.first().remove();
        }


        // clear textarea
        form.find("textarea").val("").css("height", "40px");

        // update count
        let countDiv = container.find(".comments-count");
        let currentCount = parseInt(countDiv.attr("data-count") || "0");
        let newCount = currentCount + 1;
        countDiv.attr("data-count", newCount);
        countDiv.text(newCount + " comments");

        // update the total count beside the icon
        $("#comments-count-" + postId).text(newCount);

        // scroll to bottom
        commentsList.scrollTop(commentsList[0].scrollHeight);


        // 🔥 update modal
        if ($("#postDetailsModal").hasClass("show")) {
            refreshPostModal(postId);
        }
    }).always(() => {
        submitBtn.prop("disabled", false);
    });
});


// don't call the server again [GetPostComments, GetRecentComments]
$(document).on("click", ".view-toggle", function () {
    let btn = $(this);
    let postId = btn.data("postid");

    let container = btn.closest(".comments-container");
    let commentsList = container.find(".comments-list");

    let showingAll = btn.data("showing-all") || false;

    console.log("container:", container);
    console.log("showingAll:", showingAll);

    console.log("psot id :", postId);



    if (!showingAll) {
        console.log("CALLING GetPostComments");
        $.ajax({
            url: "/Comment/GetPostComments",
            type: "GET",
            data: { postId: postId },
            success: function (result) {
                commentsList.html(result);
                btn.text("Hide comments");
                btn.data("showing-all", true);
            }
        });

    } else {
        console.log("CALLING GetRecentComments");
        $.ajax({
            url: "/Comment/GetRecentComments",
            type: "GET",
            data: { postId: postId },
            success: function (result) {
                commentsList.html(result);
                btn.text("View all commentssss");
                btn.data("showing-all", false);
            }
        });
    }
});


/////////////////////////// delete comment 
$(document).on("click", ".delete-comment-btn", function (e) { /// after deleting the comment the time ago for all comments for the post is disapear and show after x miliseconds
    e.preventDefault();

    var btn = $(this);
    var commentId = btn.data("commentid");
    var postId = btn.data("postid");

    $.ajax({
        url: "/Comment/RemovePostComment",
        type: "POST",
        data: { commentId: commentId },

        success: function (data) {

            //  Replace comments section
            $("#comments-container-" + postId).html(data);

            var newCommentsCount = $("#comments-container-" + postId).find(".comments-count").data("count")

            $("#comments-count-" + postId).text(newCommentsCount);

            // 🔥 update modal
            if ($("#postDetailsModal").hasClass("show")) {
                refreshPostModal(postId);
            }
        },
        error: function () {
            console.log("Error deleting comment");
        }
    });



});


///////////////////////////////////////////////////////////////
//// toggle post favourite
//$(document).on("click", ".fav-btn", function () {

//    const icon = $(this)
//    const postId = icon.data("postid")
//    var token = $('input[name="__RequestVerificationToken"]').val();

//    icon.toggleClass("fa-regular fa-solid");

//    $.ajax({
//      url: "/Post/TogglePostFavourite",
//        type: "POST",
//        data: {
//            PostId: postId,
//            __RequestVerificationToken: token
//        },
//        success: function (res) {

//            if (res.isFavourite) {
//                icon.removeClass("fa-regular").addClass("fa-solid");
//            } else {
//                icon.removeClass("fa-solid").addClass("fa-regular");
//            }
//        },
//        error: function () {
//            console.log("Error toggling favourite");
//            // 🔥 rollback UI
//            icon.toggleClass("fa-regular fa-solid");
//        }
//    });

//});


$(document).on("click", ".fav-btn", function () {

    const icon = $(this);
    const postId = icon.data("postid");
    const token = $('input[name="__RequestVerificationToken"]').val();

    console.log("FAvvvvvvv" + postId)

    $.ajax({
        url: "/Post/TogglePostFavourite",
        type: "POST",
        data: {
            PostId: postId,
            __RequestVerificationToken: token
        },
        success: function (res) {
            // update ALL matching icons (feed + modal safely)
            $(`.fav-btn[data-postid='${postId}']`)
                .removeClass("fa-regular fa-solid")
                .addClass(res.isFavourite ? "fa-solid" : "fa-regular");

            if ($("#postDetailsModal").hasClass("show")) {
                refreshPostModal(postId);
            }

        },
        error: function () {
            console.log("Error toggling favourite");
        }
    });
});


///////////////////////////////////////////////////////////////
// toggle post visablity
$(document).on("click", ".post-visable-btn", function (e) {
    e.preventDefault();

    const btn = $(this);
    const postId = btn.data("postid");
    const icon = btn.find("i"); // super don't forget again ==> btn.querySelector
    const text = btn.find("span");

    var token = $('input[name="__RequestVerificationToken"]').val();

    // prevent spam clicking
    btn.prop("disabled", true);

    $.ajax({
        url: "/Post/TogglePostVisability",
        type: "POST",
        data: {
            postId: postId,
            __RequestVerificationToken: token
        },
        success: function (res) {

            //  Update UI based on server response
            if (res.isPrivate) {
                icon.removeClass("fa-lock").addClass("fa-lock-open");
                text.text("Set As Public");
            } else {
                icon.removeClass("fa-lock-open").addClass("fa-lock");
                text.text("Set As Private");
            }

            //  toast / alert
            console.log(res.message);
        },
        error: function () {
            console.log("Error toggling post visibility");
        },
        complete: function () {
            btn.prop("disabled", false);
        }
    });
});


/////////////////////////////////////////////////////
// post report

//Sometimes dropdown + modal conflict
$(document).on("click", "[data-bs-toggle='modal']", function () {
    $('.dropdown-menu').removeClass('show');
});
//closes dropdown before modal opens


//ONE modal + dynamic PostId ==> inject postId
$(document).on("click", ".report-btn", function () {
    const postId = $(this).data("postid");
    $("#ReportModal input[name='PostId']").val(postId);
});

//Auto focus textarea when modal opens
$('#ReportModal').on('shown.bs.modal', function () {
    $(this).find('textarea').focus();
});

// Disable button while submitting
$("#reportForm").on("submit", function () {
    $(this).find("button[type='submit']")
        .prop("disabled", true)
        .text("Reporting...");
});

////////////////////////////////////////////////////////////////
// hide post from this user
$(document).on("submit", "#reportForm", function (e) {
    e.preventDefault();

    var form = $(this);
    form.find("button[type='submit']").prop("disabled", true);

    var postId = form.find("input[name='PostId']").val();
    var formData = form.serialize();

    $.ajax({
        url: "/Report/AddPostReport",
        type: "POST",
        data: formData,
        success: function (res) {

            if (res.alreadyReported) {
                //alert(res.message);
                return;
            }

            if (res.success) {

                // Hide post smoothly
                $("#post-" + postId).fadeOut(300, function () {
                    $(this).remove();
                });

                // close modal
                $("#ReportModal").modal("hide");
            }
        },
        error: function () {
            console.log("Error reporting post");

            // 🔁 enable again if failed
            form.find("button[type='submit']").prop("disabled", false);
        }
    });
});

////////////////////
//post details


$(document).on("click", ".post-clickable", function (e) {

    if ($(e.target).closest(".post-actions, .comment-form, .dropdown").length)
        return;

    const postId = $(this).data("postid");

    $.get("/Post/GetPostDetails", { postId }, function (res) {

        $("#postDetailsContent").find(".modal-body").html(res.html);
        $("#postDetailsContent").find(".modal-title").text(res.userFullName);

        const modal = new bootstrap.Modal("#postDetailsModal");
        modal.show();
    });
});