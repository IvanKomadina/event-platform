import { useEffect, useState } from 'react'

type ApiHealth = {
  status: string
  service: string
}

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5080'

function App() {
  const [apiHealth, setApiHealth] = useState<ApiHealth | null>(null)
  const [apiError, setApiError] = useState(false)

  useEffect(() => {
    const controller = new AbortController()

    fetch(`${apiBaseUrl}/api/health`, { signal: controller.signal })
      .then((response) => {
        if (!response.ok) throw new Error('API returned an error')
        return response.json() as Promise<ApiHealth>
      })
      .then(setApiHealth)
      .catch((error: unknown) => {
        if (error instanceof Error && error.name === 'AbortError') return
        setApiError(true)
      })

    return () => controller.abort()
  }, [])

  return (
    <main className="page-shell">
      <nav className="topbar" aria-label="Main navigation">
        <a className="wordmark" href="#home" aria-label="Gather home">
          <span className="wordmark-icon" aria-hidden="true">g</span>
          <span>gather</span>
        </a>
        <div className="nav-links">
          <a href="#discover">Discover</a>
          <a href="#organizers">For organizers</a>
        </div>
        <button className="sign-in" type="button">Sign in</button>
      </nav>

      <section className="hero" id="home">
        <div className="hero-copy">
          <p className="eyebrow"><span className="eyebrow-dot" /> A little more together</p>
          <h1>Make room<br />for <em>memorable.</em></h1>
          <p className="hero-description">
            Find your people, pick your place, and get ready for something worth showing up for.
          </p>
          <div className="hero-actions">
            <a className="button button-dark" href="#discover">Explore events <span aria-hidden="true">↗</span></a>
            <a className="text-link" href="#organizers">I’m hosting an event</a>
          </div>
          <div className="social-proof">
            <div className="avatar-stack" aria-hidden="true"><span>J</span><span>M</span><span>A</span><span>+</span></div>
            <p><strong>Good things happen</strong><br />when we get together.</p>
          </div>
        </div>

        <div className="hero-art" aria-label="Abstract illustration of an outdoor summer concert">
          <div className="sun" />
          <div className="art-label"><span className="live-dot" /> YOUR NEXT FAVORITE MEMORY</div>
          <div className="hill hill-back" />
          <div className="hill hill-front" />
          <div className="stage"><span /><span /><span /><span /><span /></div>
          <div className="crowd crowd-one" /><div className="crowd crowd-two" /><div className="crowd crowd-three" />
          <div className="art-caption"><span>01 / 03</span><span>Good music. Better company.</span><span>↗</span></div>
          <span className="spark spark-one">✳</span><span className="spark spark-two">✳</span>
        </div>
      </section>

      <section className="status-strip" aria-label="Project setup status">
        <div><span className="status-icon">01</span><span>Frontend foundation</span><span className="status-ready">Ready to grow</span></div>
        <div><span className="status-icon">02</span><span>API connection</span><span className={`api-status ${apiHealth ? 'connected' : ''}`}>{apiHealth ? 'Connected' : apiError ? 'Start the API to connect' : 'Checking…'}</span></div>
        <div><span className="status-icon">03</span><span>PostgreSQL</span><span className="status-ready">Next phase</span></div>
      </section>

      <footer id="discover"><span>Made for the moments that matter.</span><span>Event Platform · Learning project</span></footer>
    </main>
  )
}

export default App
