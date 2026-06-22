 import { useState, useEffect } from 'react'

import NavBar from './NavBar';
import Card from './Card';

const defaultval =JSON.parse('{"result":[]}');

 export default function Homepage() {
    const [homePrompt, setHomePrompt] = useState(defaultval);

    useEffect(() => {
        try {
            fetch("http://localhost:5261/api/prompt/h")
            .then((response) => response.json())
            .then((json) => setHomePrompt(json));
        }
        catch(error)
        {
            console.error(error);
        }
        
    },[]);

    let cards = [];
    if(homePrompt.result.length > 0)
    {
        const {result} = homePrompt;
        for (let i = 0; i < result.length; i++) {
            cards[i] = (
        <Card c = {`grid-item-${(i + 1)%3} inactive-card`}
            h={result[i].title}
            t={result[i].option}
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
    );
 }
 
