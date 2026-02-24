import { Link, useNavigate } from 'react-router-dom'

export default function Header() {
  const navigate = useNavigate()
  return (
    <header className="header">
      <div className="header-inner">
        <Link to="/" className="logo">Task Manager</Link>
        <button className="btn btn-primary" onClick={() => navigate('/new')}>
          + New Task
        </button>
      </div>
    </header>
  )
}
