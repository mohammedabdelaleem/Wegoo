document.addEventListener("DOMContentLoaded", function () {

  const statusUpload = document.getElementById('statusUpload');
  const imgPreview = document.getElementById('img-preview');
  
  statusUpload.addEventListener("change", () => {
    const file = statusUpload.files[0];

    if (file) {
      const url = URL.createObjectURL(file);
      imgPreview.src = url;
      imgPreview.classList.remove("d-none");

      imgPreview.onload = () => URL.revokeObjectURL(url);
    }
  });

 
});