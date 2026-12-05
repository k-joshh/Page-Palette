window.insightsCharts = (() => {
    const instances = {};

    function destroyIfExists(id) {
        if (instances[id]) {
            instances[id].destroy();
            delete instances[id];
        }
    }

    // bar chart: pace (pages or words per hour) by music genre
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
                        'rgba(74, 124, 111, 0.82)',
                        'rgba(91, 115, 153, 0.82)',
                        'rgba(132, 107, 138, 0.82)',
                        'rgba(107, 142, 120, 0.82)',
                        'rgba(181, 101, 118, 0.78)',
                        'rgba(82, 96, 109, 0.82)'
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
                        backgroundColor: '#24322c',
                        padding: 10,
                        cornerRadius: 8
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: { color: '#e6ece4' },
                        ticks: { color: '#5c6e66' }
                    },
                    x: {
                        grid: { display: false },
                        ticks: { color: '#24322c', font: { weight: '600' } }
                    }
                }
            }
        });
    }

    // line chart: minutes spent & amount completed over active days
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
                        borderColor: '#4a7c6f',
                        backgroundColor: 'rgba(74, 124, 111, 0.14)',
                        fill: true,
                        tension: 0.35,
                        pointRadius: 4,
                        pointBackgroundColor: '#4a7c6f'
                    },
                    {
                        label: amountLabel,
                        data: amountData,
                        borderColor: '#5b7399',
                        backgroundColor: 'rgba(91, 115, 153, 0.10)',
                        fill: false,
                        tension: 0.35,
                        pointRadius: 4,
                        pointBackgroundColor: '#5b7399'
                    }
                ]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                interaction: { mode: 'index', intersect: false },
                plugins: {
                    legend: {
                        labels: { color: '#24322c', boxWidth: 12 }
                    },
                    tooltip: {
                        backgroundColor: '#24322c',
                        padding: 10,
                        cornerRadius: 8
                    }
                },
                scales: {
                    y: {
                        beginAtZero: true,
                        grid: { color: '#e6ece4' },
                        ticks: { color: '#5c6e66' }
                    },
                    x: {
                        grid: { display: false },
                        ticks: { color: '#5c6e66' }
                    }
                }
            }
        });
    }

    return { renderGenreBarChart, renderHabitsLineChart };
})();