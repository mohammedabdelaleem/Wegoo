/////////////////////////////////////////////
// 🔁 CENTRALIZED MODAL REFRESH
/////////////////////////////////////////////
function refreshPostModal(postId) {
  $.get("/Post/GetPostDetails", { postId }, function (res) {
    const modal = $("#postDetailsModal");

    modal.find(".modal-body").html(res.html);
    modal.find(".modal-title").text(res.userFullName);
  });
}

/////////////////////////////////////////////
// ❤️ LIKE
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
// 💬 ADD COMMENT
/////////////////////////////////////////////
$(document).on("submit", ".comment-form", function (e) {
  e.preventDefault();

  let form = $(this);
  let postId = form.find("input[name='PostId']").val();

  $.post("/Comment/AddComment", form.serialize(), function () {

    // no risky DOM manipulation anymore
    refreshPostModal(postId);

  });
});

/////////////////////////////////////////////
// 👁 VIEW / HIDE COMMENTS
/////////////////////////////////////////////
$(document).on("click", ".view-toggle", function () {

  let btn = $(this);
  let postId = btn.data("postid");

  let container = btn.closest(".comments-container");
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

    // safe scroll
    if (commentsList[0]) {
      commentsList.scrollTop(commentsList[0].scrollHeight);
    }

  });
});

/////////////////////////////////////////////
// 🗑 DELETE COMMENT
/////////////////////////////////////////////
$(document).on("click", ".delete-comment-btn", function (e) {
  e.preventDefault();

  let btn = $(this);
  let postId = btn.data("postid");

  $.post("/Comment/RemovePostComment", {
    commentId: btn.data("commentid")
  }, function () {

    refreshPostModal(postId);

  });
});

/////////////////////////////////////////////
// 🔖 FAVOURITE
/////////////////////////////////////////////
$(document).on("click", ".fav-btn", function () {

  const postId = $(this).data("postid");

  $.post("/Post/TogglePostFavourite", { PostId: postId }, function (res) {

    // update ALL icons safely
    $(`.fav-btn[data-postid='${postId}']`)
      .removeClass("fa-regular fa-solid")
      .addClass(res.isFavourite ? "fa-solid" : "fa-regular");

    refreshPostModal(postId);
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
    console.log("RES:", res);

    const modal = $("#postDetailsModal");

    modal.find(".modal-body").html(res.html);
    modal.find(".modal-title").text(res.userFullName);

    new bootstrap.Modal(modal[0]).show();
  });
});