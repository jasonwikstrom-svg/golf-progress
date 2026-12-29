import { useEffect } from 'preact/hooks';
import { LocationProvider, Router, Route, useLocation } from 'preact-iso';
import { isLoggedIn, clearToken } from './lib/auth';
import { Login } from './pages/Login';
import { Rounds } from './pages/Rounds';
import { NewRound } from './pages/NewRound';
import { RoundDetail } from './pages/RoundDetail';
import { HoleShots } from './pages/HoleShots.jsx';
import { Analysis } from './pages/Analysis.jsx';

function RequireAuth({ children }) {
  const { route } = useLocation();
  const loggedIn = isLoggedIn();

  useEffect(() => {
    if (!loggedIn) route('/login', true);
  }, [loggedIn]);

  return loggedIn ? children : null;
}

const withAuth = (Page) => (props) => (
    <RequireAuth>
      <Page {...props} />
    </RequireAuth>
);

const RoundsPage = withAuth(Rounds);
const NewRoundPage = withAuth(NewRound);
const RoundDetailPage = withAuth(RoundDetail);

function Home() {
  const { route } = useLocation();
  useEffect(() => {
    route(isLoggedIn() ? '/rounds' : '/login', true);
  }, []);
  return null;
}

function NotFound() {
  return (
      <main class="container">
        <h1>Page not found</h1>
        <a href="/">Go to start</a>
      </main>
  );
}

function Header() {
  const { route } = useLocation();
  if (!isLoggedIn()) return null;

  function logout() {
    clearToken();
    route('/login');
  }

  return (
      <header class="site-header">
        <a href="/rounds" class="logo">Golf Progress</a>
        <button type="button" class="link" onClick={logout}>Log out</button>
      </header>
  );
}

export function App() {
  return (
      <LocationProvider>
        <Header />
        <Router>
          <Route path="/" component={Home} />
          <Route path="/login" component={Login} />
          <Route path="/rounds" component={RoundsPage} />
          <Route path="/rounds/new" component={NewRoundPage} />
          <Route path="/rounds/:id" component={RoundDetailPage} />
          <Route path="/rounds/:id/holes/:holeNumber" component={withAuth(HoleShots)} />
          <Route path="/rounds/:id/analysis" component={withAuth(Analysis)} />
          <Route default component={NotFound} />
        </Router>
      </LocationProvider>
  );
}
