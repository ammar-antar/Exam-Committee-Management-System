// Enhance unobtrusive validation: add Bootstrap's is-invalid class to invalid inputs
(function () {
  function updateInvalids() {
    document.querySelectorAll('form').forEach(function (form) {
      // for each validation message span with data-valmsg-for
      form.querySelectorAll('span[data-valmsg-for]').forEach(function (span) {
        var fieldName = span.getAttribute('data-valmsg-for');
        if (!fieldName) return;
        var message = span.textContent.trim();
        // find matching input/select/textarea by name
        var field = form.querySelector('[name="' + fieldName + '"]');
        if (field) {
          if (message && message.length > 0) {
            field.classList.add('is-invalid');
            field.classList.remove('is-valid');
          } else {
            field.classList.remove('is-invalid');
            field.classList.add('is-valid');
          }
        }
      });
    });
  }

  document.addEventListener('DOMContentLoaded', function () {
    // initial pass
    updateInvalids();

    // run after unobtrusive validation finishes
    document.querySelectorAll('form').forEach(function (form) {
      form.addEventListener('submit', function () {
        // small timeout to let client validation toggle messages
        setTimeout(updateInvalids, 10);
      });

      // update on input/change/blur
      form.addEventListener('input', updateInvalids);
      form.addEventListener('change', updateInvalids);
      form.addEventListener('blur', updateInvalids, true);
    });
  });
})();
