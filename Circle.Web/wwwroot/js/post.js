document.addEventListener("DOMContentLoaded", function () {

  const input = document.getElementById("statusUpload");
  const preview = document.getElementById("img-preview");

  // pages without the create-post modal (Friends, Settings, ...)
  if (!input || !preview) return;

  let lastFile = null;
  let currentUrl = null;


  function restoreLastFile() {
    //  Recreate FileList using DataTransfer
    const dataTransfer = new DataTransfer();
    dataTransfer.items.add(lastFile);

    input.files = dataTransfer.files;

    // restore preview
    if (currentUrl) URL.revokeObjectURL(currentUrl);

    currentUrl = URL.createObjectURL(lastFile);
    preview.src = currentUrl;
  }


  input.addEventListener("change", () => {

    const file = input.files[0];

    //  If user canceled → restore last file
    if (!file) {
      if (lastFile) {
        restoreLastFile();
      }
      return;
    }

    //  New file selected
    lastFile = file;

    if (currentUrl) URL.revokeObjectURL(currentUrl);

    currentUrl = URL.createObjectURL(file);
    preview.src = currentUrl;
    preview.classList.remove("d-none");
  });



});


