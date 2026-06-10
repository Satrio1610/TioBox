import { useState } from 'react'

import './App.css'
import './navbar.tsx'
import NavBar from './navbar.tsx'

function App() {
  const [count, setCount] = useState(0)

  return (
    <>
    <NavBar />
    <div className="grid-column-8">
    <div>
      <h1>WELCOME,</h1>
      <p>
        If you are looking for something to draw, perchance you will be interested in:
      </p>
    </div>
    <div>

    </div>
    <div>
      If this still does not inspire you, give the wheel another spin to see what other things it can come up with! 
    </div>
    </div>
    </>
  )
}

export default App
