import { useState } from 'preact/hooks';
import { useLocation } from 'preact-iso';
import { api } from '../lib/api';

const today = new Date().toISOString().slice(0, 10);

export function NewRound() {
    const { route } = useLocation();
    const [courseName, setCourseName] = useState('');
    const [date, setDate] = useState(today);
    const [holeCount, setHoleCount] = useState(18);
    const [pars, setPars] = useState(Array(18).fill(4));
    const [error, setError] = useState('');
    const [saving, setSaving] = useState(false);

    function setPar(index, value) {
        setPars((prev) => prev.map((par, i) => (i === index ? Number(value) : par)));
    }

    async function handleSubmit(event) {
        event.preventDefault();
        setError('');
        setSaving(true);
        try {
            const round = await api('/api/rounds', {
                method: 'POST',
                body: { courseName, date, pars: pars.slice(0, holeCount) },
            });
            route(`/rounds/${round.id}`);
        } catch (err) {
            setError(err.message);
            setSaving(false);
        }
    }

    const totalPar = pars.slice(0, holeCount).reduce((sum, par) => sum + par, 0);

    return (
        <main class="container narrow">
            <a href="/rounds">‹ Back to rounds</a>
            <h1>New round</h1>

            <form onSubmit={handleSubmit}>
                <label for="course">Course (required)</label>
                <input
                    id="course"
                    required
                    maxLength={100}
                    value={courseName}
                    onInput={(e) => setCourseName(e.currentTarget.value)}
                />

                <label for="date">Date (required)</label>
                <input
                    id="date"
                    type="date"
                    required
                    value={date}
                    onInput={(e) => setDate(e.currentTarget.value)}
                />

                <fieldset>
                    <legend>Number of holes</legend>
                    {[9, 18].map((count) => (
                        <label key={count} class="inline">
                            <input
                                type="radio"
                                name="holes"
                                checked={holeCount === count}
                                onChange={() => setHoleCount(count)}
                            />
                            {count} holes
                        </label>
                    ))}
                </fieldset>

                <fieldset>
                    <legend>Par per hole (total par {totalPar})</legend>
                    <div class="par-grid">
                        {pars.slice(0, holeCount).map((par, index) => (
                            <label key={index} class="par-cell">
                                Hole {index + 1}
                                <select value={par} onChange={(e) => setPar(index, e.currentTarget.value)}>
                                    <option value="3">3</option>
                                    <option value="4">4</option>
                                    <option value="5">5</option>
                                </select>
                            </label>
                        ))}
                    </div>
                </fieldset>

                {error && <p role="alert" class="error">{error}</p>}

                <button type="submit" disabled={saving}>
                    {saving ? 'Saving…' : 'Create round'}
                </button>
            </form>
        </main>
    );
}