export function initSupportEmail() {
  emailjs.init("WVLZSUNJGx-h7LUj0");

  const supportForm = document.getElementById("support-form");
  const supportBtn = document.getElementById("support-btn");
  const supportMailBtn = document.getElementById("support-submitbtn");
  const timeField = document.getElementById("support-time");

  if (supportBtn && supportForm) {
    supportBtn.addEventListener("click", (e) => {
      e.stopPropagation();
      supportForm.classList.toggle("show-support");
    });
  }

  if (supportForm && supportMailBtn && timeField) {
    supportForm.addEventListener("submit", (event) => {
      event.preventDefault();
      timeField.value = new Date().toLocaleString();
      supportMailBtn.value = "Sending...";

      emailjs
        .sendForm("service_si11afr", "template_dxhwsnb", supportForm)
        .then(
          () => {
            supportMailBtn.value = "Send Email";
            alert("Sent!");
            supportForm.classList.remove("show-support");
            supportForm.reset();
          },
          (err) => {
            supportMailBtn.value = "Send Email";
            alert(JSON.stringify(err));
            supportForm.reset();
          }
        );
    });
  }

  document.addEventListener("click", (e) => {
    if (supportForm && supportBtn) {
      if (!supportForm.contains(e.target) && !supportBtn.contains(e.target)) {
        supportForm.classList.remove("show-support");
      }
    }
  });
}
