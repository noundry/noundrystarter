window.NoundryStarter = window.NoundryStarter || {};
window.NoundryStarter.Customers = {
    editCustomer() {
        return {
            customer: { Id: '', FirstName: '', LastName: '', Email: '', Phone: '', Company: '', Notes: '' },
            init() {
                window.addEventListener('edit-customer', (e) => {
                    this.customer = e.detail;
                    this.$dispatch('open-modal', 'edit-customer');
                });
            }
        };
    }
};
