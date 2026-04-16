// ==========================
// 🎯 STORIES SLIDER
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
// 📸 IMAGE PREVIEW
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



// ==========================
// 🚀 CREATE STORY (AJAX)
// ==========================

$("#story-form").on("submit", function (e) {

  e.preventDefault();

  const form = $(this);
  const formData = new FormData(this);
  const btn = form.find("button[type='submit']");

  // 🔒 Anti-forgery token
  formData.append(
    "__RequestVerificationToken",
    $('input[name="__RequestVerificationToken"]').val()
  );

  // Disable button
  btn.prop("disabled", true).text("Uploading...");

  $.ajax({
    url: "/Home/CreateStory",
    type: "POST",
    data: formData,
    processData: false,
    contentType: false,

    success: function (html) {

      const $html = $(html);
      const userId = $html.data("userid");

      // 🔁 Replace or Add story
      let existing = $(`.story[data-userid='${userId}']`);

      if (existing.length > 0) {
        existing.replaceWith($html);
      } else {
        $("#stories-container").append($html);
      }

      // 🔄 Reset form
      $("#storyUpload").val('');
      $("#preview").attr("src", "").addClass("d-none");

      btn.prop("disabled", false).text("Share Story");

      // 🔥 Close modal (Bootstrap 5)
      const modalEl = document.getElementById('createStoryModal');
      const modal = bootstrap.Modal.getInstance(modalEl);

      if (modal) modal.hide();
    },

    error: function () {
      btn.prop("disabled", false).text("Share Story");
      console.log("Error uploading story");
    }
  });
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
 
*/
