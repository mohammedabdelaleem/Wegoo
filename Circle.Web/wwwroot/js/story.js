// ==========================
//  STORIES SLIDER
// ==========================

const track = document.querySelector(".stories-track");
const next = document.querySelector(".next");
const prev = document.querySelector(".prev");

let position = 0;

function getStoryWidth() {
  const firstStory = document.querySelector(".story");
  if (!firstStory) return 0;

  return firstStory.offsetWidth + 12; // gap
}

// Attach events safely
if (track && next && prev) {

  next.addEventListener("click", () => {
    const move = getStoryWidth() * 3;

    const maxScroll = track.scrollWidth - track.parentElement.offsetWidth;

    position += move;

    if (position > maxScroll) position = maxScroll;

    track.style.transform = `translateX(-${position}px)`;
  });

  prev.addEventListener("click", () => {
    const move = getStoryWidth() * 3;

    position -= move;

    if (position < 0) position = 0;

    track.style.transform = `translateX(-${position}px)`;
  });
}


// ==========================
// IMAGE PREVIEW
// ==========================

$("#storyUpload").on("change", function () {

    const file = this.files[0];

    if (!file) return;

    if (!file.type.startsWith("image")) {
        alert("Only images are allowed");
        $(this).val('');
        return;
    }

    const reader = new FileReader();

    reader.onload = function (e) {
        $("#preview")
            .attr("src", e.target.result)
            .removeClass("d-none");
    };

    reader.readAsDataURL(file);
});

// ========================================
// STORY SUBMIT BUTTON VISIBILITY
// ========================================

function toggleStorySubmitButton() {

    const hasImage = $("#storyUpload")[0].files.length > 0;

    $("#storySubmitBtn").toggleClass(
        "d-none",
        !hasImage
    );
}


// Listen only to Story image changes
document.addEventListener("imageChanged", function (e) {

    if (e.detail.inputId === "storyUpload") {
        toggleStorySubmitButton();
    }

});


// ========================================
// CREATE STORY (AJAX)
// ========================================

$(document).on("submit", "#story-form", function (e) {

    e.preventDefault();

    const form = this;
    const formData = new FormData(form);

    const btn = $("#storySubmitBtn");

    // Validate selected image
    const selectedFile = $("#storyUpload")[0].files[0];

    if (!WegooImageFilter.story.validateImage(selectedFile)) {
        return;
    }

    // Story requires an image
    if (!selectedFile) {
        return;
    }

    // Append antiforgery token only if not already included
    const token = $('input[name="__RequestVerificationToken"]').first().val();

    if (token && !formData.has("__RequestVerificationToken")) {
        formData.append("__RequestVerificationToken", token);
    }

    btn.prop("disabled", true).text("Uploading...");

    $.ajax({
        url: "/Story/CreateStory",
        type: "POST",
        data: formData,
        processData: false,
        contentType: false,

        success: function (newStory) {

            const $newStory = $(newStory).filter(".story");

            const addStory = $(".add-story");

            const userId = $newStory.data("userid");

            let existing = $(`.story[data-userid='${userId}']`);

            if (existing.length > 0) {

                // User already has a story -> replace it
                existing.replaceWith($newStory);

            } else {

                // Add new story
                $newStory.hide()
                    .insertAfter(addStory)
                    .fadeIn(300);
            }

            toastr.success("Story created successfully");

            // Reset form and image filter
            form.reset();

            WegooImageFilter.story.reset();

            toggleStorySubmitButton();

            // Close modal
            const modalEl = document.getElementById("createStoryModal");

            const modal = bootstrap.Modal.getInstance(modalEl);

            if (modal) {
                modal.hide();
            }
        },

        error: function (xhr) {

            console.error("Story upload error:", xhr);

            toastr.error(
                xhr.responseJSON?.message || "Failed to upload story."
            );
        },

        complete: function () {

            btn.prop("disabled", false)
                .text("Share Story");

            toggleStorySubmitButton();
        }
    });

});


// =================================
//  Show All User Stories images
// =================================

$(document).on("click", ".user-story", function (e) {

  e.preventDefault();

  const userId = $(this).data("userid");

  //console.log("Clicked user:", userId);

  $.ajax({
    url: "/Story/GetUserStories",
    type: "GET",
    data: { userId: userId },

    success: function (html) {

      // inject into modal
      $("#allStoriesModal .modal-body").html(html);

      // show modal manually
      const modal = new bootstrap.Modal(document.getElementById("allStoriesModal"));
      modal.show();

      // display user full name 
      //const userFullName = $("#storyCarousel").data("user-fullname");
            const userFullName = $("#storyCarousel").attr("data-user-fullname");
      //      .attr() always reads fresh from DOM

      $("#exampleModalLabel").text(userFullName)



      // auto play
      $('#storyCarousel').carousel({
        interval: 3000
      });

      // pause on hover
      $('#storyCarousel').hover(
        () => $('#storyCarousel').carousel('pause'),
        () => $('#storyCarousel').carousel('cycle')
      );  

    },

    error: function () {
      console.log("Error loading stories");
    }
  });

});

// ========================================
// RESET STORY MODAL
// ========================================

$("#createStoryModal").on("hidden.bs.modal", function () {

    $("#story-form")[0].reset();

    WegooImageFilter.story.reset();

    $("#storySubmitBtn")
        .prop("disabled", false)
        .text("Share Story");

    toggleStorySubmitButton();

});
/*
  offsetWidth : Visible width of the element (including padding + border)
          “What I can SEE on the screen”
          "what user sees 👀"

  scrollWidth : Total width of ALL content inside (including hidden overflow)
          “How big the content REALLY is”
          "what exists behind the scenes 🎬"
 
  Imagine your stories row:
    [ visible area = 300px ]    ==> offsetWidth  ==> visible viewport
    [ total content = 900px ]   ==> scrollWidth  ==> full width of all stories

    --clientWidth: offsetWidth but without border
 

    $html : this means this variable is a jquery object ,
    Because jQuery gives methods like:
      $html.hide()
      $html.fadeIn()
      $html.after()

      But raw HTML string cannot: html.hide() ❌
*/
