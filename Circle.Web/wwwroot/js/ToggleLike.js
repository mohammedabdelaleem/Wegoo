$(document).on("submit", ".like-form", function (eo) {

  eo.preventDefault(); //stop refresh

  let form = $(this);
  let postId = form.find("input[name='PostId']").val();

  $.ajax({
    url: '/Home/TogglePostLike',
    type: "POST",
    data: {
      PostId: postId,
      __RequestVerificationToken: $('input[name="__RequestVerificationToken"]').val()
    },
    success: function (data) {

      //  update ONLY this post
      $("#like-section-" + postId).html(data);
      console.log(data)
    },
    error: function () {
      alert("Error occurred");
    }
  });

});