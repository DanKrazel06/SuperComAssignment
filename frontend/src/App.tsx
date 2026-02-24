import { Provider } from 'react-redux'
import { BrowserRouter, Routes, Route, Navigate } from 'react-router-dom'
import { store } from './store'
import Header from './components/Header'
import TasksPage from './pages/TasksPage'
import TaskFormPage from './pages/TaskFormPage'

export default function App() {
  return (
    <Provider store={store}>
      <BrowserRouter>
        <Header />
        <main className="container">
          <Routes>
            <Route path="/" element={<TasksPage />} />
            <Route path="/new" element={<TaskFormPage />} />
            <Route path="/edit/:id" element={<TaskFormPage />} />
            <Route path="*" element={<Navigate to="/" replace />} />
          </Routes>
        </main>
      </BrowserRouter>
    </Provider>
  )
}
