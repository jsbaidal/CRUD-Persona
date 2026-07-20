import { useEffect, useState } from 'react'
import { API_URL } from './api'
import './App.css'

function PersonaCard({ persona }) {
  return (
    <div className="persona-card">
      <h3>{persona.nombre}</h3>
      <p>{persona.email}</p>
      <p>{persona.edad} años</p>
    </div>
  )
}

function App() {
  const [personas, setPersonas] = useState([])

  useEffect(() => {
    fetch(API_URL)
      .then((res) => res.json())
      .then(setPersonas)
  }, [])

  return (
    <div className="persona-list">
      {personas.map((p) => (
        <PersonaCard key={p.id} persona={p} />
      ))}
    </div>
  )
}

export default App