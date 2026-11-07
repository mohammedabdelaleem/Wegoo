
/////////////////////////////////////////////
// 🚩 REPORT
/////////////////////////////////////////////

//Sometimes dropdown + modal conflict
$(document).on("click", "[data-bs-toggle='modal']", function() {
    $('.dropdown-menu').removeClass('show');
});
//closes dropdown before modal opens


//ONE modal + dynamic PostId ==> inject postId
$(document).on("click", ".report-btn", function() {
    const postId = $(this).data("postid");
    $("#ReportModal input[name='PostId']").val(postId);
});

//Auto focus textarea when modal opens
$('#ReportModal').on('shown.bs.modal', function() {
    $(this).find('textarea').focus();
});

// Disable button while submitting
$("#reportForm").on("submit", function() {
    $(this).find("button[type='submit']")
        .prop("disabled", true)
        .text("Reporting...");
});

////////////////////////////////////////////////////////////////
// hide post from this user
$(document).on("submit", "#reportForm", function(e) {
    e.preventDefault();

    var form = $(this);
    form.find("button[type='submit']").prop("disabled", true);

    var postId = form.find("input[name='PostId']").val();
    var formData = form.serialize();

    $.ajax({
    url: "/Report/AddPostReport",
        type: "POST",
        data: formData,
        success: function(res) {

            if (res.alreadyReported)
            {
                toastr.error(res.message, "Reported", {
                timeOut: 3000,
                    closeButton: true,
                    progressBar: true
                });
                return;
            }

            if (res.success)
            {


              // enable button after submitting
                $(this).find("button[type='submit']")
                  .prop("disabled", false)
                  .text("Report");
           

                // Hide post smoothly
                $("#post-" + postId).fadeOut(300, function() {
                    $(this).remove();
                });

                // close modal
                $("#ReportModal").modal("hide");

                toastr.error(res.message, "Reported", {
                timeOut: 3000,
                    closeButton: true,
                    progressBar: true
                });
            }
        },
        error: function() {
            console.log("Error reporting post");

            // 🔁 enable again if failed
            form.find("button[type='submit']").prop("disabled", false);
        }
    });
});



////////
///

$(document).on("submit", "#reportForm", function(e) {

    e.preventDefault();

    const form = $(this);

    const submitBtn = form.find("button[type='submit']");

    submitBtn
        .prop("disabled", true)
        .text("Reporting...");

    $.ajax({
    url: "/Report/AddPostReport",
        type: "POST",
        data: form.serialize(),

        success: function(res) {

            if (res.alreadyReported)
            {

                submitBtn
                    .prop("disabled", false)
                    .text("Report");

                toastr.warning(res.message);

                return;
            }

            if (res.success)
            {

                $("#post-" + res.postId).fadeOut(300, function() {
                    $(this).remove();
                });

                $("#ReportModal").modal("hide");

                toastr.success(res.message);
            }

            submitBtn
                .prop("disabled", false)
                .text("Report");
        },

        error: function() {

            submitBtn
                .prop("disabled", false)
                .text("Report");

            toastr.error("Something went wrong.");
        }
    });
});

/////////////

$("#statusForm").submit(function (e) {

    e.preventDefault();
    let action = "EditPost"
    const postId = $("#statusForm-PostId").val();
    console.log(postId)

    if (postId == 0) {
        action = "CreatePost"
    }

    const formData = new FormData(this);

    $("#statusSubmitBtn")
        .prop("disabled", true)
        .text("Saving...");

    console.log(avtion)
    $.ajax({

        url: `/Post/${action}`,

        type: "POST",

        data: formData,

        processData: false,

        contentType: false,

        success: function (res) {

            console.log(res);

            if (action === "CreatePost") {

                // TODO: Append the newly created post HTML here.
                // We need your _SinglePost partial for this.

            }
            else {

                //--------------------------------
                // Edit: Content
                //--------------------------------

                $("#post-content-" + res.postId)
                    .text(res.content);

                //--------------------------------
                // Edit: Image
                //--------------------------------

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
                    }
                    else {

                        imageElement.attr(
                            "src",
                            `/Uploads/Posts/${res.imgName}?v=${Date.now()}`
                        ).show();
                    }
                }
                else {
                    imageContainer.empty();
                }
            }

            //--------------------------------
            // Close Modal
            //--------------------------------

            bootstrap.Modal
                .getOrCreateInstance(
                    document.getElementById("createStatusModal")
                ).hide();

            //--------------------------------
            // Toast
            //--------------------------------

            toastr.success(
                action === "CreatePost"
                    ? "Post created successfully"
                    : "Post updated successfully"
            );
        },
        error: function () {

            toastr.error(
                "Failed to update post");
        },

        complete: function () {

            $("#statusSubmitBtn")
                .prop("disabled", false)
                .text("Save Changes");
        }
    });
});

