window.insightsCharts = (() => {
    const instances = {};

    function destroyIfExists(id) {
        if (instances[id]) {
            instances[id].destroy();
            delete instances[id];
        }
    }

    function renderGenreBarChart(canvasId, labels, values, unitLabel) {
        const el = document.getElementById(canvasId);
        if (!el || typeof Chart === 'undefined') return;

        destroyIfExists(canvasId);

        instances[canvasId] = new Chart(el, {
            type: 'bar',
            data: {
                labels: labels,
                datasets: [{
                    label: unitLabel,
                    data: values,
                    backgroundColor: [
                        'rgba(180, 83, 9, 0.80)',
                        'rgba(190, 18, 60, 0.78)',
                        'rgba(55, 48, 163, 0.78)',
                        'rgba(21, 128, 61, 0.78)',
                        'rgba(109, 40, 217, 0.78)',
                        'rgba(68, 64, 60, 0.78)'
                    ],
                    borderRadius: 8,
                    borderSkipped: false
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: { display: false },
                    tooltip: {
                        backgroundColor: '#2c2420',
                        padding: 10,
                        cornerRadius: 8
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: { color: '#efe9df' },
                        ticks: { color: '#6b5c52' }
                    },
                    x: {
                        grid: { display: false },
                        ticks: { color: '#2c2420', font: { weight: '600' } }
                    }
                }
            }
        });
    }

    function renderHabitsLineChart(canvasId, labels, minutesData, amountData, amountLabel) {
        const el = document.getElementById(canvasId);
        if (!el || typeof Chart === 'undefined') return;

        destroyIfExists(canvasId);

        instances[canvasId] = new Chart(el, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [
                    {
                        label: 'Minutes Spent',
                        data: minutesData,
                        borderColor: '#b45309',
                        backgroundColor: 'rgba(180, 83, 9, 0.12)',
                        fill: true,
                        tension: 0.35,
                        pointRadius: 4,
                        pointBackgroundColor: '#b45309'
                    },
                    {
                        label: amountLabel,
                        data: amountData,
                        borderColor: '#3730a3',
                        backgroundColor: 'rgba(55, 48, 163, 0.08)',
                        fill: false,
                        tension: 0.35,
                        pointRadius: 4,
                        pointBackgroundColor: '#3730a3'
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: {
                        labels: { color: '#2c2420', boxWidth: 12 }
                    },
                    tooltip: {
                        backgroundColor: '#2c2420',
                        padding: 10,
                        cornerRadius: 8
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: { color: '#efe9df' },
                        ticks: { color: '#6b5c52' }
                    },
                    x: {
                        grid: { display: false },
                        ticks: { color: '#6b5c52' }
                    }
                }
            }
        });
    }

    return { renderGenreBarChart, renderHabitsLineChart };
})();