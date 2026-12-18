import { useEffect, useState } from 'preact/hooks';
import { api } from '../lib/api';

export function Rounds() {
    const [rounds, setRounds] = useState([null]);
    const [error, setError] = useState('');
    
    useEffect(() => {
        api('/api/rounds').then(setRounds).catch((err) => setError(err.message));
    }, []);
    
    return (
        <main class="container">
            <div class="page-header">
                <h1>My rounds</h1>
                <a class="button" href="/rounds/new">* New round</a>
            </div>

            {error && <p role="alert" class="error">{error}</p>}
            {!rounds && !error && <p>Loading...</p>}
            {rounds?.length === 0 && <p>No rounds yet. Create your first one!</p>}
            
            <ul class="card-list">
                {rounds?.map((round) => (
                    <li key={round.id}>
                        <a href={`/rounds/${round.id}`} class="card">
                            <strong>{round.courseName}</strong>
                            <span class="muted">
                                {round.date} | {round.holeCount} holes | par {round.totalPar}
                            </span>
                        </a>
                    </li>
                ))}
            </ul>
        </main>
    );
}