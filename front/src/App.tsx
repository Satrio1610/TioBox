import { useState, useEffect } from 'react'

import './App.css'
import './navbar.tsx'
import NavBar from './navbar.tsx'
import Card  from './card.tsx'

function App() {
  const [homePrompt, setHomePrompt] = useState(null)

  useEffect(() => {
    fetch("http://localhost:5261/api/prompt/h")
    .then((response) => response.json())
    .then((json) => setHomePrompt(json));
  },[]);

  let cards = []; 
  if(homePrompt != null)
  {
    console.log("test");
for (let i = 0; i < homePrompt.result.length; i++) {
    cards[i] = (
      <Card c = {`grid-item${i} inactive-card`}
        h={homePrompt.result[i].title}
        t={homePrompt.result[i].option}
        key={i}
      />
    );
  }
  }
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
      {cards}
    </div>
    <div>
      If this still does not inspire you, give the wheel another spin to see what other things it can come up with! 
    </div>
    </div>
    </>
  )
}

export default App
