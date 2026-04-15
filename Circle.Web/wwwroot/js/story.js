const track = document.querySelector(".stories-track");
const next = document.querySelector(".next");
const prev = document.querySelector(".prev");

const story = document.querySelector(".story");

let position = 0;

function getStoryWidth() {
    return story.offsetWidth + 12; // gap ////offsetWidth/////
}

next.addEventListener("click", () => {
    const move = getStoryWidth() * 3;

    const maxScroll = track.scrollWidth - track.parentElement.offsetWidth;

    position += move;

    if (position > maxScroll) position = maxScroll;

    track.style.transform = `translateX(-${position}px)`;


    //console.log(position)
    //console.log(move)
    //console.log(maxScroll)

});

prev.addEventListener("click", () => {
    const move = getStoryWidth() * 3;

    position -= move;

    if (position < 0) position = 0;

    track.style.transform = `translateX(-${position}px)`;

    console.log(position)
    console.log(move)
});


//uploading
$("#storyUpload").on("change", function () {
    const file = this.files[0];

    if (file) {
        const reader = new FileReader();

        reader.onload = function (e) {
            $("#preview")
                .attr("src", e.target.result)
                .removeClass("d-none");
        };

        reader.readAsDataURL(file);
    }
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


$("#story-form").on("submit", function (e) {
    e.preventDefault();

    console.log("Story From")

    const formData = new FormData(this);
    const btn = $(this).find("button[type='submit']");
    btn.prop("disabled", true);

    $.ajax({
        url: "/Home/CreateStory",
        type: "POST",
        data: formData,
        processData: false,
        contentType: false,

        success: function (html) {

            const userId = $(html).data("userid");

            // 🔥 Check if user already has story
            let existing = $(`.story[data-userid='${userId}']`);

            if (existing.length > 0) {
                // 🔁 Replace (update latest story UI)
                existing.replaceWith(html);
            } else {
                // ➕ Add new
                $("#stories-container").prepend(html);
            }

            // reset form
            $("#storyUpload").val('');
            $("#preview").addClass("d-none");
            btn.prop("disabled", false);

            $("#createStoryModal").modal('hide');
        },

        error: function () {
            btn.prop("disabled", false);
            console.log("Error uploading story");
        }
    });
});

