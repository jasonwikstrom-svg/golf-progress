import { useEffect, useRef } from 'preact/hooks';
import { TabulatorFull as Tabulator } from 'tabulator-tables';
import 'tabulator-tables/dist/css/tabulator_simple.min.css';
import { CATEGORY_LABELS, formatSg } from '../lib/format';

export function ShotsTable({ shots }) {
    const ref = useRef(null);

    useEffect(() => {
        const table = new Tabulator(ref.current, {
            data: shots,
            layout: 'fitColumns',
            initialSort: [{ column: 'holeNumber', dir: 'asc' }],
            columns: [
                { title: 'Hole', field: 'holeNumber', sorter: 'number', width: 70 },
                { title: 'Shot', field: 'shotNumber', sorter: 'number', width: 70 },
                { title: 'Lie', field: 'lie' },
                { title: 'Distance (m)', field: 'distanceM', sorter: 'number', hozAlign: 'right' },
                {
                    title: 'Category',
                    field: 'category',
                    formatter: (cell) => CATEGORY_LABELS[cell.getValue()] ?? cell.getValue(),
                },
                {
                    title: 'Penalty',
                    field: 'penalty',
                    width: 90,
                    formatter: (cell) => (cell.getValue() ? 'Yes' : ''),
                },
                {
                    title: 'SG',
                    field: 'strokesGained',
                    sorter: 'number',
                    hozAlign: 'right',
                    formatter: (cell) => {
                        const value = cell.getValue();
                        cell.getElement().classList.add(value < 0 ? 'sg-loss' : 'sg-gain');
                        return formatSg(value);
                    },
                },
            ],
        });
        
        return () => table.destroy();
    }, [shots]);

    return <div ref={ref} class="shots-table" />;
}