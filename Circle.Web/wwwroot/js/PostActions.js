/////////////////////////////////////////////
//  CENTRALIZED MODAL REFRESH
/////////////////////////////////////////////
function refreshPostModal(postId) {
  $.get("/Post/GetPostDetails", { postId }, function (res) {
    const modal = $("#postDetailsModal");

    modal.find(".modal-body").html(res.html);
    modal.find(".modal-title").text(res.userFullName);
  });
}

/////////////////////////////////////////////
//  LIKE
/////////////////////////////////////////////
$(document).on("submit", ".like-form", function (e) {
  e.preventDefault();

  let form = $(this);
  let postId = form.find("input[name='PostId']").val();

  $.post("/Post/TogglePostLike", form.serialize(), function (html) {

    // update ALL instances (feed + modal)
    $(`.like-section[data-postid='${postId}']`).html(html);

    refreshPostModal(postId);
  });
});





/////////////////////////////////////////////
//  ADD COMMENT
/////////////////////////////////////////////

$(document).on("submit", ".comment-form", function (eo) {
    eo.preventDefault();

    let form = $(this);
    let post = form.closest(".post-card");
    let postId = form.find("input[name='PostId']").val();

    let container = post.find("[data-comments-container]");
    let commentsList = container.find(".comments-list");

    if (!commentsList.length) {
        console.warn("comments-list not found for post:", postId);
        return;
    }

    let content = form.find("textarea").val().trim();
    if (!content) return;

    let submitBtn = form.find(".comment-btn");
    submitBtn.prop("disabled", true);

    $.post("/Comment/AddComment", form.serialize(), function (result) {

        container.find(".no-comments").remove();
        commentsList.append(result);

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

        if (comments.length > 3) {
            comments.first().remove();
        }

        form.find("textarea").val("").css("height", "40px");

        let countDiv = container.find(".comments-count");
        let newCount = (parseInt(countDiv.attr("data-count") || "0") + 1);

        countDiv.attr("data-count", newCount);
        countDiv.text(newCount + " comments");

        // ✅ sync everywhere
        $(`.post-card[data-postid='${postId}']`)
            .find("[id^='comments-count-']")
            .text(newCount);

        if (commentsList[0]) {
            commentsList.scrollTop(commentsList[0].scrollHeight);
        }

        if ($("#postDetailsModal").hasClass("show")) {
            refreshPostModal(postId);
       }

    }).always(() => {
        submitBtn.prop("disabled", false);
    });
});


/////////////////////////////////////////////
// 👁 VIEW / HIDE COMMENTS
/////////////////////////////////////////////
$(document).on("click", ".view-toggle", function () {

    let btn = $(this);
    let postId = btn.data("postid");

    let container = btn.closest("[data-comments-container]");
    let commentsList = container.find(".comments-list");

    if (!commentsList.length) {
        console.warn("comments-list not found for post:", postId);
        return;
    }

    let showingAll = btn.data("showing-all") || false;

    let url = showingAll
        ? "/Comment/GetRecentComments"
        : "/Comment/GetPostComments";

    $.get(url, { postId }, function (res) {

        commentsList.html(res);

        btn.text(showingAll ? "View all comments" : "Hide comments");
        btn.data("showing-all", !showingAll);

        if (commentsList[0]) {
            commentsList.scrollTop(commentsList[0].scrollHeight);
        }

    });
});


/////////////////////////////////////////////
// 🗑 DELETE COMMENT
/////////////////////////////////////////////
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

/////////////////////////////////////////////
// 🔖 FAVOURITE
/////////////////////////////////////////////
//$(document).on("click", ".fav-btn", function () {

//  const postId = $(this).data("postid");

//  $.post("/Post/TogglePostFavourite", { PostId: postId }, function (res) {

//    // update ALL icons safely
//    $(`.fav-btn[data-postid='${postId}']`)
//      .removeClass("fa-regular fa-solid")
//      .addClass(res.isFavourite ? "fa-solid" : "fa-regular");

//      if ($("#postDetailsModal").hasClass("show")) {
//          refreshPostModal(postId);
//      }  });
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



/////////////////////////////////////////////
// 🔐 VISIBILITY
/////////////////////////////////////////////
$(document).on("click", ".post-visable-btn", function (e) {
  e.preventDefault();

  const btn = $(this);
  const postId = btn.data("postid");
  const icon = btn.find("i");
  const text = btn.find("span");

  btn.prop("disabled", true);

  $.post("/Post/TogglePostVisability", { postId }, function (res) {

    if (res.isPrivate) {
      icon.removeClass("fa-lock").addClass("fa-lock-open");
      text.text("Set As Public");
    } else {
      icon.removeClass("fa-lock-open").addClass("fa-lock");
      text.text("Set As Private");
    }

  }).always(() => {
    btn.prop("disabled", false);
  });
});

/////////////////////////////////////////////
// 🚩 REPORT
/////////////////////////////////////////////
$(document).on("click", ".report-btn", function () {
  const postId = $(this).data("postid");
  $("#ReportModal input[name='PostId']").val(postId);
});

/////////////////////////////////////////////
// 📄 OPEN POST MODAL
/////////////////////////////////////////////
$(document).on("click", ".post-clickable", function (e) {

  if ($(e.target).closest(".post-actions, .comment-form, .dropdown").length)
    return;

  const postId = $(this).data("postid");

  $.get("/Post/GetPostDetails", { postId }, function (res) {
    //console.log("RES:", res);

    const modal = $("#postDetailsModal");

    modal.find(".modal-body").html(res.html);
    modal.find(".modal-title").text(res.userFullName);

    new bootstrap.Modal(modal[0]).show();
  });
});