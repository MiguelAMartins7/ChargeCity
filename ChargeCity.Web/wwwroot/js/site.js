const current = document.getElementById('current');
const target = document.getElementById('target');
function validateTarget() {
    target.setCustomValidity(target.value !== '' && current.value !== '' &&
        Number(target.value) < Number(current.value)
        ? 'A carga desejada não pode ser menor que a atual.' : '');
}
current.addEventListener('input', validateTarget);
target.addEventListener('input', validateTarget);
validateTarget();
