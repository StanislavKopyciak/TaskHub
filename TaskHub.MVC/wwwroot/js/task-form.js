// Scoped to task forms only. Other forms (notably logout) are never intercepted.
function initTaskForm(id) {
    const form = document.getElementById(id);
    if (!form) return;
    const hours = form.elements.namedItem("Hours");
    const minutes = form.elements.namedItem("Minutes");
    function validateDuration() {
        const zero = hours.value !== "" && minutes.value !== "" &&
            Number(hours.value) === 0 && Number(minutes.value) === 0;
        minutes.setCustomValidity(zero ? "Тривалість має бути більшою за 0 хвилин." : "");
    }
    hours.addEventListener("input", validateDuration);
    minutes.addEventListener("input", validateDuration);
    form.addEventListener("submit", function (event) {
        validateDuration();
        if (!form.checkValidity()) {
            event.preventDefault();
            form.reportValidity();
        }
    });
}
