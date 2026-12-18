import { useState } from 'preact/hooks';
import { useLocation } from 'preact-iso';
import { api } from '../lib/api';
import { setToken } from '../lib/auth';

export function Login() {
    const { route } = useLocation();
    const [mode, setMode] = useState('login');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [error, setError] = useState('');
    const [loading, setLoading] = useState(false);
    
    const isLogin = mode === 'login';
    
    async function handleSubmit(event) {
        event.preventDefault();
        setError('');
        setLoading(true);
        try {
            const result = await api(`/api/auth/${mode}`, {
                method: 'POST',
                body: { email, password },
            });
            setToken(result.token);
            route('/rounds');
        } catch (err) {
            setError(err.message);
        } finally {
            setLoading(false);
        }
    }
    
    return (
        <main class="container narrow">
            <h1>{isLogin ? 'Login' : 'Create account'}</h1>
            
            <form onSubmit={handleSubmit}>
                <label for="email">Email (required)</label>
                <input
                    id="email"
                    type="email"
                    required
                    autocomplete="email"
                    value={email}
                    onInput={(e) => setEmail(e.currentTarget.value)}
                />
                
                <label for="password">Password (required{isLogin ? '' : ', at least 8 characters'})</label>
                <input
                    id="password"
                    type="password"
                    required
                    minlength={isLogin ? undefined : 8}
                    autocomplete={isLogin ? 'current-password' : 'new-password'}
                    value={password}
                    onInput={(e) => setPassword(e.currentTarget.value)}
                />

                {error && <p role="alert" class="error">{error}</p>}
                
                <button type="submit" disabled={loading}>
                    {loading ? 'Please wait...' : isLogin ? 'Login' : 'Create account'}
                </button>
            </form>
            
            <button type="button" class="link" onClick={() => setMode(isLogin ? 'register' : 'login')}>
                {isLogin ? 'No account? Create one' : 'Already have an account? Login'}
            </button>
        </main>
    );
}