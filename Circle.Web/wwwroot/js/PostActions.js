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
    //  Edit
    /////////////////////////////////////////////
    $(document).on("click", ".post-edit-btn", function () {

        const postId = $(this).data("postid");

        $.ajax({
            url: "/Post/GetPostForEdit",
            type: "GET",
            data: { postId: postId },

            success: function (post) {

                $("#statusForm-PostId").val(post.postId);

                $("#statusText").val(post.content);

                $("#statusModalTitle")
                    .text("Edit Post");

                $("#statusSubmitBtn")
                    .text("Save Changes");

                WegooImageFilter.post.setExistingImage(
                    post.imgName
                        ? `/Uploads/Posts/${encodeURIComponent(post.imgName)}`
                        : null
                );
            }
        });
    });



/// hide share status till content or image entered
$(document).ready(function () {

    const $statusText = $("#statusText");
    const $statusUpload = $("#statusUpload");
    const $submitBtn = $("#statusSubmitBtn");

    // pages without the create-post modal (Friends, Settings, ...)
    if (!$statusText.length || !$statusUpload.length) return;

    function toggleSubmitButton() {

        const hasContent = $statusText.val().trim().length > 0;
        const hasImage = $statusUpload[0].files.length > 0;

        $submitBtn.toggleClass(
            "d-none",
            !hasContent && !hasImage
        );
    }

    // Text changes
    $statusText.on("input", toggleSubmitButton);

    // Image selection
    $statusUpload.on("change", toggleSubmitButton);

    // Image removal
    $(document).on("imageChanged", toggleSubmitButton);

    // Initial state
    toggleSubmitButton();

    document.addEventListener("imageChanged", toggleSubmitButton);

});

////////



    $("#statusForm").submit(function (e) {

        e.preventDefault();


        // Validate image before AJAX submission.
        const selectedFile = $("#statusUpload")[0].files[0];

        if (!WegooImageFilter.post.validateImage(selectedFile)) {
            return;
        }   




        let action = "EditPost";

        const postId = $("#statusForm-PostId").val();

        if (postId == 0) {
            action = "CreatePost";
        }

        const formData = new FormData(this);

        $("#statusSubmitBtn")
            .prop("disabled", true)
            .text("Saving...");

        $.ajax({
            url: `/Post/${action}`,
            type: "POST",
            data: formData,
            processData: false,
            contentType: false,

            success: function (res) {


                if (action === "CreatePost") {

                    const safeName = $("<div>")
                        .text(res.userFullName || "")
                        .html();

                    const safeContent = $("<div>")
                        .text(res.content || "")
                        .html();

                    const safeImageName = encodeURIComponent(res.userImageName || "x.png");
                    const safeUserId = encodeURIComponent(res.userId);

                    const postId = res.postId;
                    const imgName = res.imgName
                        ? encodeURIComponent(res.imgName)
                        : null;

                    const newPost = `
            <article class="post-card"
                     data-postid="${postId}"
                     data-userfullname="${safeName}"
                     id="post-${postId}">

                <!-- HEADER -->
                <div class="post-header d-flex align-items-center justify-content-between">

                    <a href="/User/Details?userId=${safeUserId}"
                       class="text-decoration-none">

                        <div class="d-flex align-items-center">

                            <img class="header-img"
                                 src="/Uploads/Users/${safeImageName}" />

                            <div class="ms-3">
                                <div class="fw-bold text-dark">${safeName}</div>

                                <small class="text-muted post-time"
                                       data-time="${res.createdDate}"></small>
                            </div>

                        </div>
                    </a>

                    <!-- DROPDOWN -->
                    <div class="dropdown dropstart">

                        <button class="ellipsis dropdown-toggle"
                                id="postManagement-${postId}"
                                data-bs-toggle="dropdown"
                                aria-expanded="false">

                            <i class="fa-solid fa-ellipsis"></i>

                        </button>

                        <ul class="dropdown-menu dropdown-menu-postManagement"
                            aria-labelledby="postManagement-${postId}">

                            <li>
                                <a class="dropdown-item"
                                   role="button"
                                   onclick="deletePost(${postId})">

                                    <i class="fa-solid fa-trash-can"></i>
                                    Delete Post

                                </a>
                            </li>

                            <li>
                                <a class="dropdown-item post-visable-btn"
                                   data-postid="${postId}"
                                   href="#">

                                    <i class="fa-solid fa-lock"></i>
                                    <span>Set As Public</span>

                                </a>
                            </li>

                            <li>
                                <a class="dropdown-item post-edit-btn"
                                   data-postid="${postId}"
                                   data-bs-toggle="modal"
                                   data-bs-target="#createStatusModal">

                                    <i class="fa-solid fa-pen-to-square"></i>
                                    Edit

                                </a>
                            </li>

                        </ul>

                    </div>

                </div>

                <!-- CONTENT -->
                <div class="post-clickable" data-postid="${postId}">

                    <div id="post-content-${postId}" class="post-text">
                        ${safeContent}
                    </div>

                    <div class="post-image"
                         id="post-image-container-${postId}">

                        ${imgName ? `
                            <img id="post-image-${postId}"
                                 src="/Uploads/Posts/${imgName}"
                                 class="img-fluid rounded" />
                        ` : ""}

                    </div>

                </div>

                <!-- ACTIONS -->
                <div class="post-actions d-flex justify-content-between align-items-center">

                    <div class="d-flex gap-4">

                        <div class="action like">

                            <form class="like-form"
                                  action="/Post/TogglePostLike"
                                  method="post">

                                <div class="like-section"
                                     id="like-section-${postId}"
                                     data-postid="${postId}">

                                    <input type="hidden"
                                           name="PostId"
                                           value="${postId}" />

                                    <input type="hidden"
                                           name="PostUserId"
                                           value="${res.userId}" />

                                    <button type="submit" class="heart-btn">
                                        <i class="fa-regular fa-heart"></i>
                                    </button>

                                    <span>0</span>

                                </div>

                            </form>

                        </div>

                        <div class="action comment">
                            <i class="fa-regular fa-comment-dots"></i>
                            <span id="comments-count-${postId}">0</span>
                        </div>

                    </div>

                    <div class="action save">
                        <i class="fa-regular fa-bookmark fav-btn"
                           id="fav-btn-${postId}"
                           data-postid="${postId}"
                           data-postuserid="${res.userId}">
                        </i>
                    </div>

                </div>

                <!-- COMMENT INPUT -->
                <form action="/Comment/AddComment"
                      method="post"
                      class="comment-form d-flex align-items-center gap-2">

                    <input type="hidden"
                           name="PostId"
                           value="${postId}" />

                    <input type="hidden"
                           name="UserId"
                           value="${res.userId}" />

                    <input type="hidden"
                           name="UserProfileImageName"
                           value="${res.userImageName || "x.png"}" />

                    <input type="hidden"
                           name="PostUserId"
                           value="${res.userId}" />

                    <a href="/User/Details?userId=${safeUserId}">
                        <img class="header-img"
                             src="/Uploads/Users/${safeImageName}" />
                    </a>

                    <div class="flex-grow-1">
                        <textarea name="Content"
                                  class="comment-input"
                                  placeholder="Write a comment..."
                                  rows="1"></textarea>
                    </div>

                    <button type="submit" class="comment-btn">Post</button>

                </form>

                <!-- COMMENTS -->
                <div class="comments-container mt-2"
                     id="comments-container-${postId}"
                     data-comments-container>

                    <div class="comments-header">

                        <div class="comments-count text-muted mb-1"
                             data-count="0">
                            0 comments
                        </div>

                    </div>

                    <div class="comments-list">
                        <small class="text-muted no-comments">
                            No comments yet
                        </small>
                    </div>

                </div>

            </article>
        `;

                    $("#empty-posts").remove();

                    $("#posts-container").prepend(newPost);

                    // Initialize post time formatting if necessary.

                    toastr.success("Post created successfully");
                }
                else {

                    $("#post-content-" + res.postId)
                        .text(res.content);

                    const imageElement = $("#post-image-" + res.postId);
                    const imageContainer = $("#post-image-container-" + res.postId);

                    if (res.imgName) {

                        if (imageElement.length === 0) {
                            imageContainer.html(`
                                <img
                                    id="post-image-${res.postId}"
                                    class="img-fluid rounded"
                                    src="/Uploads/Posts/${res.imgName}?v=${Date.now()}"
                                />
                            `);
                        } else {
                            imageElement.attr(
                                "src",
                                `/Uploads/Posts/${res.imgName}?v=${Date.now()}`
                            ).show();
                        }

                    } else {
                        imageContainer.empty();
                    }

                    toastr.success("Post updated successfully");
                }

                bootstrap.Modal
                    .getOrCreateInstance(
                        document.getElementById("createStatusModal")
                    ).hide();

                if (action === "CreatePost") {

                    $("#statusForm")[0].reset();

                    $("#statusForm-PostId").val(0);

                    WegooImageFilter.post.reset();

                    $("#statusModalTitle").text("Create Status");
                }
            },

            error: function (xhr) {
                toastr.error(
                    xhr.responseJSON?.message || "Failed to save post"
                );
            },

            complete: function () {
                $("#statusSubmitBtn")
                    .prop("disabled", false)
                    .text(action === "CreatePost" ? "Share Status" : "Save Changes");
            }
        });
    });

    $("#createStatusModal").on("hidden.bs.modal", function () {

        // $("#PostId").val(0);
        $("#statusForm-PostId").val(0);

        $("#RemoveImage").val(false);

        $("#statusText").val("");

        WegooImageFilter.post.reset();

        $("#statusModalTitle")
            .text("Create Status");

        $("#statusSubmitBtn")
            .text("Share Status");
    });


/////////////////////////////////////////////
//  LIKE
/////////////////////////////////////////////
$(document).on("submit", ".like-form", function (e) {
    e.preventDefault();

    let form = $(this);
    let postId = form.find("input[name='PostId']").val();
    let postUserId = form.find("input[name='PostUserId']").val();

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

    let container = post.find(".comments-container");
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

        let count = parseInt(countDiv.attr("data-count"));
        if (isNaN(count)) count = 0;

        let newCount = count + 1;

        //  sync ALL posts (feed + modal)
        $(`.post-card[data-postid='${postId}']`)
            .find(".comments-count")
            .each(function () {
                $(this)
                    .attr("data-count", newCount)
                    .text(newCount + " comments");
            });

        //  sync icon
        $(`.post-card[data-postid='${postId}']`)
            .find("[id^='comments-count-']")
            .text(newCount);

        // scroll
        if (commentsList[0]) {
            commentsList.scrollTop(commentsList[0].scrollHeight);
        }

        //  NO refreshPostModal here

    }).always(() => {
        submitBtn.prop("disabled", false);
    });
});





/////////////////////////////////////////////
// 👁 VIEW / HIDE COMMENTS
/////////////////////////////////////////////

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





/////////////////////////////////////////////
// 🗑 DELETE COMMENT
/////////////////////////////////////////////


$(document).on("click", ".delete-comment-btn", function (e) { /// after deleting the comment the time ago for all comments for the post is disapear and show after x miliseconds
    e.preventDefault();

    var btn = $(this);
    var commentId = btn.data("commentid");
    var postId = btn.data("postid");



    // alert 
    const isDarkMode = false;

    const swalTheme = {
        background: isDarkMode ? "#1e1e2f" : "#ffffff",
        textColor: isDarkMode ? "#dcdcdc" : "#333",
        confirmButtonColor: isDarkMode ? "#4a90e2" : "#3085d6",
        cancelButtonColor: isDarkMode ? "#e74c3c" : "#d33",
    };

    Swal.fire({
        title: "Are you sure?",
        text: "You won't be able to revert this!",
        icon: "warning",
        showCancelButton: true,
        confirmButtonText: "Yes, delete it!",
        background: swalTheme.background,
        color: swalTheme.textColor,
        confirmButtonColor: swalTheme.confirmButtonColor,
        cancelButtonColor: swalTheme.cancelButtonColor
    }).then((result) => {


        if (!result.isConfirmed) return;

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
                toastr.error("Something went wrong");
            }
        });

    });
})


/////////////////////////////////////////////
// 🔖 FAVOURITE
/////////////////////////////////////////////
$(document).on("click", ".fav-btn", function () {

    const icon = $(this);
    const postId = icon.data("postid");
    const postUserId = icon.data("postuserid");
    const token = $('input[name="__RequestVerificationToken"]').val();

    $.ajax({
        url: "/Post/TogglePostFavourite",
        type: "POST",
        data: {
            PostId: postId,
            PostUserId: postUserId,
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
// $("#reportForm").on("submit", function () {
//     $(this).find("button[type='submit']")
//         .prop("disabled", true)
//         .text("Reporting...");
// });

////////////////////////////////////////////////////////////////
// hide post from this user
$(document).on("submit", "#reportForm", function (e) {
    e.preventDefault();

    var form = $(this);
    const submitBtn = form.find("button[type='submit']");

    submitBtn
        .prop("disabled", true)
        .text("Reporting...");

    var postId = form.find("input[name='PostId']").val();
    var formData = form.serialize();

    $.ajax({
        url: "/Report/AddPostReport",
        type: "POST",
        data: formData,
        success: function (res) {

            if (res.alreadyReported) {

                submitBtn
                    .prop("disabled", false)
                    .text("Report");

                toastr.warning(res.message);
                // toastr.error(res.message, "Reported", {
                //   timeOut: 3000,
                //   closeButton: true,
                //   progressBar: true
                // });

                return;
            }

            if (res.success) {


                // enable button after submitting
                $(this).find("button[type='submit']")
                    .prop("disabled", false)
                    .text("Report");


                // Hide post smoothly
                $("#post-" + postId).fadeOut(300, function () {
                    $(this).remove();
                });

                // close modal
                $("#ReportModal").modal("hide");

                toastr.success(res.message);
            }

            submitBtn
                .prop("disabled", false)
                .text("Report");

        },
        error: function () {
            console.log("Error reporting post");

            submitBtn
                .prop("disabled", false)
                .text("Report");

            toastr.error("Something went wrong.");

        }
    });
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