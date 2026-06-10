import { useState } from 'react'

import './App.css'
import './navbar.tsx'
import NavBar from './navbar.tsx'
import Card  from './card.tsx'

function App() {
  const [count, setCount] = useState(0)

  return (
    <>
    <NavBar />
    <div className="container">
    <div>
      <h1>WELCOME,</h1>
      <p>
        If you are looking for something to draw, perchance you may be interested in:
      </p>
    </div>
    <div className='grid-1-3'> 
      <Card c={"grid-item-1 inactive-card"}></Card>
      <Card c={"grid-item-2 inactive-card"}></Card>
      <Card c={"grid-item-3 inactive-card"}></Card>
    </div>
    <div>
      If this still does not inspire you, give the wheel another spin to see what other things it can come up with! 
    </div>
    </div>
    </>
  )
}

export default App
