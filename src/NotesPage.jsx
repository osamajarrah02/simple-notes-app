import { useEffect, useState } from 'react'

function NotesPage() {
  const [notes, setNotes] = useState([])

  useEffect(() => {
    getNotes()
  }, [])

  function getNotes() {
    fetch('https://localhost:7043/api/Notes')
      .then(response => response.json())
      .then(data => setNotes(data))
      .catch(error => console.log(error))
  }

  function deleteNote(noteId) {
    fetch(`https://localhost:7043/api/Notes/${noteId}`, {
      method: 'DELETE'
    })
      .then(() => {
        setNotes(notes.filter(note => note.noteId !== noteId))
      })
      .catch(error => console.log(error))
  }

  return (
    <div>
      <h1>All Notes</h1>

      {notes.map(note => (
        <div key={note.noteId}>
          <h2>{note.title}</h2>

          <p>{note.content}</p>

          <button onClick={() => deleteNote(note.noteId)}>
            Delete
          </button>
        </div>
      ))}
    </div>
  )
}

export default NotesPage