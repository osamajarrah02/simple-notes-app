import { BrowserRouter, Routes, Route, Link } from 'react-router-dom'

import NotesPage from './NotesPage'
import AddNotePage from './AddNotePage'

function App() {
  return (
    <BrowserRouter>
      <nav>
        <Link to="/">Notes</Link>

        <br />

        <Link to="/add-note">Add Note</Link>
      </nav>

      <Routes>
        <Route path="/" element={<NotesPage />} />

        <Route path="/add-note" element={<AddNotePage />} />
      </Routes>
    </BrowserRouter>
  )
}

export default App