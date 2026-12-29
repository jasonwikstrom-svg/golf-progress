import { useEffect, useState } from 'preact/hooks';
import { useRoute } from 'preact-iso';
import { api } from '../lib/api';
import { CATEGORY_LABELS, formatSg } from '../lib/format';
import { ShotsTable } from '../components/ShotsTable';

export function Analysis() {
    const { params } = useRoute();
    const [analysis, setAnalysis] = useState(null);
    const [error, setError] = useState('');

    useEffect(() => {
        api(`/api/rounds/${params.id}/analysis`).then(setAnalysis).catch((err) => setError(err.message));
    }, [params.id]);

    if (error) return <main class="container"><p role="alert" class="error">{error}</p></main>;
    if (!analysis) return <main class="container"><p>Loading…</p></main>;

    const back = <a href={`/rounds/${params.id}`}>‹ Back to round</a>;
    const compared = analysis.handicap > 0 ? `a ${analysis.handicap}-handicap golfer` : 'a scratch golfer';

    if (analysis.holesLogged === 0) {
        return (
            <main class="container">
                {back}
                <h1>Analysis</h1>
                <p>No shots logged yet. Log shots on at least one hole to see your strokes gained.</p>
            </main>
        );
    }

    // Bars are scaled to the largest value, at least 1 stroke
    const max = Math.max(1, ...analysis.categories.map((c) => Math.abs(c.strokesGained)));

    return (
        <main class="container">
            {back}
            <h1>Analysis</h1>
            <p class="muted">
                {analysis.courseName} · {analysis.date} · {analysis.holesLogged} of {analysis.holeCount} holes logged
            </p>

            <section class="card sg-card" aria-labelledby="sg-heading">
                <h2 id="sg-heading">Strokes gained</h2>
                <p class="muted">Compared with {compared}</p>

                <div class="sg-total">
                    <span>Total strokes gained</span>
                    <strong class={analysis.total < 0 ? 'sg-loss' : 'sg-gain'}>{formatSg(analysis.total)}</strong>
                </div>

                <ul class="sg-bars">
                    {analysis.categories.map((c) => {
                        const width = (Math.abs(c.strokesGained) / max) * 50;
                        const negative = c.strokesGained < 0;
                        return (
                            <li key={c.category} class="sg-row">
                                <span class="sg-label">{CATEGORY_LABELS[c.category]}</span>
                                <span class="sg-track" aria-hidden="true">
                                    <span
                                        class={`sg-bar ${negative ? 'sg-bar-loss' : 'sg-bar-gain'}`}
                                        style={negative
                                            ? { right: '50%', width: `${width}%` }
                                            : { left: '50%', width: `${width}%` }}
                                    />
                                </span>
                                <span class={`sg-value ${negative ? 'sg-loss' : 'sg-gain'}`}>
                                    {c.shots > 0 ? formatSg(c.strokesGained) : '–'}
                                </span>
                            </li>
                        );
                    })}
                </ul>

                {analysis.weakest && (
                    <p>
                        Biggest loss: <strong>{CATEGORY_LABELS[analysis.weakest]}</strong>
                    </p>
                )}
            </section>

            <section aria-labelledby="shots-heading">
                <h2 id="shots-heading">All shots</h2>
                <p class="muted">Click a column header to sort, e.g. by SG to find your worst shots.</p>
                <ShotsTable shots={analysis.shots} />
            </section>
        </main>
    );
}