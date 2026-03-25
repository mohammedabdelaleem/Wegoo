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
const input = document.getElementById("storyUpload");
const preview = document.getElementById("preview");

input.addEventListener("change", () => {
    const file = input.files[0];

    if (file) {
        preview.src = URL.createObjectURL(file);
        preview.classList.remove("d-none");
    }
});