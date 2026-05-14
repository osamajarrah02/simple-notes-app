import { useState } from 'react'

function AddNotePage() {
  const [title, setTitle] = useState('')
  const [content, setContent] = useState('')

  function addNote(e) {
    e.preventDefault()

    const newNote = {
      title,
      content
    }

    fetch('https://localhost:7043/api/Notes', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json'
      },
      body: JSON.stringify(newNote)
    })
      .then(response => response.json())
      .then(() => {
        setTitle('')
        setContent('')
      })
      .catch(error => console.log(error))
  }

  return (
    <div>
      <h1>Add Note</h1>

      <form onSubmit={addNote}>
        <input
          type="text"
          placeholder="Title"
          value={title}
          onChange={(e) => setTitle(e.target.value)}
        />

        <input
          type="text"
          placeholder="Content"
          value={content}
          onChange={(e) => setContent(e.target.value)}
        />

        <button type="submit">
          Add Note
        </button>
      </form>
    </div>
  )
}

export default AddNotePage