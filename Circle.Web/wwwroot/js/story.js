const track = document.querySelector(".stories-track");
const next = document.querySelector(".next");
const prev = document.querySelector(".prev");

const card = document.querySelector(".story");

let position = 0;

function getCardWidth() {
  return card.offsetWidth + 12; // gap
}

next.addEventListener("click", () => {
  const move = getCardWidth() * 3;

  const maxScroll = track.scrollWidth - track.parentElement.offsetWidth;

  position += move;

  if (position > maxScroll) position = maxScroll;

  track.style.transform = `translateX(-${position}px)`;
});

prev.addEventListener("click", () => {
  const move = getCardWidth() * 3;

  position -= move;

  if (position < 0) position = 0;

  track.style.transform = `translateX(-${position}px)`;
});