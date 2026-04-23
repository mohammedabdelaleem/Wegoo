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
//  IMAGE PREVIEW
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
//  CREATE STORY (AJAX)
// ==========================


//$("#story-form").on("submit", ...)
//If form is rendered AFTER JS loads → handler fails silently.

$(document).on("submit", "#story-form", function (e) {

  //console.log("SUBMIT FIRED");

  e.preventDefault();

  const form = $(this);
  const formData = new FormData(this);
  const btn = form.find("button[type='submit']");

  formData.append(
    "__RequestVerificationToken",
    $('input[name="__RequestVerificationToken"]').val()
  );

  btn.prop("disabled", true).text("Uploading...");

  $.ajax({
    url: "/Story/CreateStory",
    type: "POST",
    data: formData,
    processData: false,
    contentType: false,

    success: function (newStory) {

      //console.log("SUCCESS RESPONSE:", newStory);

      const $newStory = $(newStory).filter(".story");
      //console.log("$newStory = ", $newStory);
      // filter check the html comming is the outer wrapper has the class named story , if not it will be empty.
      // find is super , it search for the outer wrapper and inside it untill the last child


      const addStory = $(".add-story");

      //$newStory.hide();
      //addStory.after($newStory);
      //$html.fadeIn(300);


      const userId = $newStory.data("userid");

      let existing = $(`.story[data-userid='${userId}']`);

      if (existing.length > 0) {
        // user already has story → replace
        existing.replaceWith($newStory);
      } else {

        //display: none → opacity: 0 → opacity: 1
        $newStory.hide().insertAfter(addStory).fadeIn(300);
      }

      btn.prop("disabled", false).text("Share Story");


      // Reset form
      $("#storyUpload").val('');
      $("#preview").attr("src", "").addClass("d-none");

      btn.prop("disabled", false).text("Share Story");

      const modalEl = document.getElementById('createStoryModal');
      let modal = bootstrap.Modal.getInstance(modalEl);
      if (!modal) modal = new bootstrap.Modal(modalEl);
      modal.hide();
    },

    error: function (err) {
      console.log("ERROR:", err);
      btn.prop("disabled", false).text("Share Story");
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
