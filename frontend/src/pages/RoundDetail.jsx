import { useEffect, useState } from 'preact/hooks';
import { useRoute } from 'preact-iso';
import { api } from '../lib/api';

export function RoundDetail() {
    const { params } = useRoute();
    const [round, setRound] = useState(null);
    const [error, setError] = useState('');

    useEffect(() => {
        api(`/api/rounds/${params.id}`).then(setRound).catch((err) => setError(err.message));
    }, [params.id]);

    if (error) return <main class="container"><p role="alert" class="error">{error}</p></main>;
    if (!round) return <main class="container"><p>Loading…</p></main>;

    return (
        <main class="container">
            <a href="/rounds">‹ Back to rounds</a>
            <h1>{round.courseName}</h1>
            <p class="muted">
                {round.date} · {round.holes.length} holes · par {round.totalPar} · handicap {round.handicapAtTime}
            </p>

            <table>
                <caption>Holes</caption>
                <thead>
                <tr><th scope="col">Hole</th><th scope="col">Par</th></tr>
                </thead>
                <tbody>
                {round.holes.map((hole) => (
                    <tr key={hole.id}>
                        <td>{hole.holeNumber}</td>
                        <td>{hole.par}</td>
                    </tr>
                ))}
                </tbody>
            </table>
        </main>
    );
}