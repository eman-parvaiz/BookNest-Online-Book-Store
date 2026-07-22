$(function () {
    const data = window.dashboardCharts || {};
    const palette = ['#7dd3fc', '#c084fc', '#facc15', '#34d399', '#fb7185', '#f97316'];
    const gridColor = 'rgba(226, 232, 240, 0.14)';
    const textColor = '#d7dde8';

    Chart.defaults.color = textColor;
    Chart.defaults.borderColor = gridColor;
    Chart.defaults.font.family = "'Segoe UI', system-ui, sans-serif";

    function ensureData(labels, values, fallbackLabel) {
        if (labels && labels.length) {
            return { labels, values };
        }
        return { labels: [fallbackLabel], values: [0] };
    }

    const orders = ensureData(data.orderLabels, data.orderValues, 'No orders');
    new Chart(document.getElementById('orderAmountChart'), {
        type: 'bar',
        data: {
            labels: orders.labels,
            datasets: [{
                label: 'Amount',
                data: orders.values,
                backgroundColor: '#7dd3fc',
                borderRadius: 8
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { display: false } },
            scales: {
                y: { beginAtZero: true, grid: { color: gridColor } },
                x: { grid: { display: false } }
            }
        }
    });

    const categories = ensureData(data.categoryLabels, data.categoryValues, 'No books');
    new Chart(document.getElementById('booksByCategoryChart'), {
        type: 'pie',
        data: {
            labels: categories.labels,
            datasets: [{
                data: categories.values,
                backgroundColor: palette,
                borderColor: '#202a3b',
                borderWidth: 2
            }]
        },
        options: {
            responsive: true,
            plugins: { legend: { position: 'bottom' } }
        }
    });

    const topBooks = ensureData(data.topBookLabels, data.topBookValues, 'No sales yet');
    new Chart(document.getElementById('topSellingBooksChart'), {
        type: 'bar',
        data: {
            labels: topBooks.labels,
            datasets: [{
                label: 'Quantity Sold',
                data: topBooks.values,
                backgroundColor: '#c084fc',
                borderRadius: 8
            }]
        },
        options: {
            indexAxis: 'y',
            responsive: true,
            plugins: { legend: { display: false } },
            scales: {
                x: { beginAtZero: true, grid: { color: gridColor } },
                y: { grid: { display: false } }
            }
        }
    });
});
