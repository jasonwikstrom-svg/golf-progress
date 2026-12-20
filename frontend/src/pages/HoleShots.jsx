import { useEffect, useState } from "preact/hooks";
import { useLocation, useRoute } from 'preact-iso';
import { api } from '../lib/api';

const LIES = ['Fairway', 'Rough', 'Sand', 'Recovery', 'Green'];

const emptyShot = (lie) => ({ distanceToHoleM: '', lie, penalty: false});

export function HoleShots() {
    const { params } = useRoute();
    const { route } = useLocation();
    const roundId = params.id;
    const holeNumber = Number(params.holeNumber);

    const [round, setRound] = useState(null);
    const [shots, setShots] = useState(null);
    const [error, setError] = useState('');
    const [saving, setSaving] = useState(false);

    useEffect(() => {
        setShots(null);
        setError('');
        Promise.all([
            api(`/api/rounds/${roundId}`),
            api(`/api/rounds/${roundId}/holes/${holeNumber}/shots`),
        ])
            .then(([roundData, holeData]) => {
                setRound(roundData);
                setShots(holeData.shots.length > 0
                    ? holeData.shots.map(({ distanceToHoleM, lie, penalty }) => ({ distanceToHoleM, lie, penalty }))
                    : [emptyShot('Tee')]);
            })
            .catch((err) => setError(err.message));
    }, [roundId, holeNumber]);

    if (error && !shots) return <main class="container"><p role="alert" class="error">{error}</p></main>;
    if (!round || !shots) return <main class="container"><p>Loading...</p></main>;

    const hole = round.holes.find((h) => h.holeNumber === holeNumber);
    const isLastHole = holeNumber >= round.holes.length;
    const score = shots.length + shots.filter((s) => s.penalty).length;

    const updateShot = (index, field, value) =>
        setShots(shots.map((s, i) => (i === index ? { ...s, [field]: value } : s)));

    const addShot = () => {
        const lastLie = shots[shots.length - 1].lie;
        setShots([...shots, emptyShot(lastLie === 'Green' ? 'Green' : 'Fairway')]);
    };

    const removeShot = (index) => setShots(shots.filter((_, i) => i !== index));

    const save = async (goNext) => {
        setSaving(true);
        setError('');
        try {
            await api(`/api/rounds/${roundId}/holes/${holeNumber}/shots`, {
                method: 'PUT',
                body: {
                    shots: shots.map((s) => ({ ...s, distanceToHoleM: Number(s.distanceToHoleM) })),
                },
            });
            route(goNext && !isLastHole
                ? `/rounds/${roundId}/holes/${holeNumber + 1}`
                : `/rounds/${roundId}`);
        } catch (err) {
            setError(err.message);
        } finally {
            setSaving(false);
        }
    };

    return (
        <main class="container">
            <a href={`/rounds/${roundId}`}>‹ Back to round</a>
            <h1>Hole {holeNumber}</h1>
            <p class="muted">
                {round.courseName} · par {hole?.par} · score {score}
            </p>

            <p>Enter where the ball was <strong>before</strong> each shot. Tick penalty on the shot after a drop.</p>

            <form onSubmit={(e) => { e.preventDefault(); save(true); }}>
                <ol class="shot-list">
                    {shots.map((shot, i) => (
                        <li key={i} class="shot-row">
                            <span class="shot-number">Shot {i + 1}</span>

                            <label>
                                Distance (m)
                                <input
                                    type="number"
                                    min="0.1"
                                    max="700"
                                    step="0.1"
                                    required
                                    value={shot.distanceToHoleM}
                                    onInput={(e) => updateShot(i, 'distanceToHoleM', e.currentTarget.value)}
                                />
                            </label>

                            <label>
                                Lie
                                {i === 0 ? (
                                    <input value="Tee" disabled />
                                ) : (
                                    <select
                                        value={shot.lie}
                                        onChange={(e) => updateShot(i, 'lie', e.currentTarget.value)}
                                    >
                                        {LIES.map((lie) => <option key={lie} value={lie}>{lie}</option>)}
                                    </select>
                                )}
                            </label>

                            {i > 0 && (
                                <label class="checkbox">
                                    <input
                                        type="checkbox"
                                        checked={shot.penalty}
                                        onChange={(e) => updateShot(i, 'penalty', e.currentTarget.checked)}
                                    />
                                    Penalty
                                </label>
                            )}

                            {i > 0 && (
                                <button
                                    type="button"
                                    class="button-secondary"
                                    aria-label={`Remove shot ${i + 1}`}
                                    onClick={() => removeShot(i)}
                                >
                                    Remove
                                </button>
                            )}
                        </li>
                    ))}
                </ol>

                <button type="button" class="button-secondary" onClick={addShot} disabled={shots.length >= 15}>
                    + Add shot
                </button>

                {error && <p role="alert" class="error">{error}</p>}

                <div class="actions">
                    <button
                        type="button"
                        class="button-secondary"
                        disabled={saving}
                        onClick={(e) => e.currentTarget.form.reportValidity() && save(false)}
                    >
                        Save
                    </button>
                    <button type="submit" disabled={saving}>
                        {isLastHole ? 'Save & finish' : 'Save & next hole'}
                    </button>
                </div>
            </form>
        </main>
    );
}