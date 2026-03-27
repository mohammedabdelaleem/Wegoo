
// JS for Preview & Fake Submission

const statusUpload = document.getElementById('statusUpload');
const imgPreview = document.getElementById('img-preview');
const statusForm = document.getElementById('statusForm');
const statusText = document.getElementById('statusText');


statusUpload.addEventListener("change", () => {
  const file = statusUpload.files[0];

  if (file) {
    imgPreview.src = URL.createObjectURL(file);
    imgPreview.classList.remove("d-none");
  }
});


// Fake Form Submission
statusForm.addEventListener('submit', function (eo) {
  eo.preventDefault();
  const text = statusText.value;
  const imgSrc = imgPreview.src;


  // Reset modal
  statusText.value = '';
  imgPreview.src = '';
  imgPreview.classList.add('d-none');
  statusUpload.value = '';

  // Close modal
  const modalEl = document.getElementById('createStatusModal');
  const modal = bootstrap.Modal.getInstance(modalEl);
  modal.hide();

  //// Optional: show fake success alert
  //alert('Status shared successfully (fake)!');
});
