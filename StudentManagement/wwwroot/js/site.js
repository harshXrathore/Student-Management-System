// Auto-dismiss success alerts after 4s
document.addEventListener('DOMContentLoaded', () => {
    const alert = document.querySelector('.toast-alert');
    if (alert) {
        setTimeout(() => {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            bsAlert.close();
        }, 4000);
    }
});
