import { useEffect, useState, useRef } from 'react'

import NavBar from './NavBar.tsx'
import Card from './Card.tsx'
export default function Prompt() {

  function renderPromptSetSelection() 
  {
    let options = []; 
    if(PromptSet != null)
    {
      
      for(let i = 0; i < PromptSet.length; i++)
      {
        options[i] = <><option value={i} key={i}>{PromptSet[i].promptSetName}</option></>;
      }
    }
    else 
    {
      return <>
        <option value="1">1</option>
        <option value="2">2</option>
        </>
    }

    return options;
  }

  function renderCards(){
    if(PromptSet != null)
    {
      console.log(SetIndex);
        let selectedSet = PromptSet[SetIndex];
        if(selectedSet == null)
    {
      return <>
       <Card c ="grid-item-1 inactive-card"
              h="test header"
              t="test text 1"
              key="1"
          />
          <Card c ="grid-item-2 inactive-card"
              h="test header"
              t="test text 2"
              key="2"
          />
          <Card c ="grid-item-3 inactive-card"
              h="test header"
              t="test text 3"
              key="3"
          />
          <Card c ="grid-item-1 inactive-card"
              h="test header"
              t="test text 4"
              key="4"
          />
          <Card c ="grid-item-2 inactive-card"
              h="test header"
              t="test text 5"
              key="5"
          />
          <Card c ="grid-item-3 inactive-card"
              h="test header"
              t="test text 6"
              key="6"
          /></>
    }
    else 
    {
      let options = []
      for(let i = 0; i < selectedSet.storedOptions.length ; i++)
      {
        options[i] = <>
         <Card c = {`grid-item-${(i + 1)%3} inactive-card`}
            h={selectedSet.storedOptions[i].promptCategoryName}
            t={selectedSet.storedOptions[i].promptOptionName}
            key={i}
        />
        </>
      }

      return options;
    }
    } else 
    {
      return <>
       <Card c ="grid-item-1 inactive-card"
              h="test header"
              t="test text 1"
              key="1"
          />
          <Card c ="grid-item-2 inactive-card"
              h="test header"
              t="test text 2"
              key="2"
          />
          <Card c ="grid-item-3 inactive-card"
              h="test header"
              t="test text 3"
              key="3"
          />
          <Card c ="grid-item-1 inactive-card"
              h="test header"
              t="test text 4"
              key="4"
          />
          <Card c ="grid-item-2 inactive-card"
              h="test header"
              t="test text 5"
              key="5"
          />
          <Card c ="grid-item-3 inactive-card"
              h="test header"
              t="test text 6"
              key="6"
          /></>
    }
  }

  function onPromptSelectionChange()
  {
    var selectedOptions = SelectionRef.current.selectedOptions;
    
    // will only take 1
    setSetIndex(parseInt(selectedOptions[0].value));
  }

  function RandomizePrompt()
  {
    var curPrompt = PromptSet[SetIndex];
    fetch(`http://localhost:5261/api/prompt/PromptPageSet?clientid=${curPrompt.promptSetClientID}`)
    .then((response) => response.json())
    .then((json) => {
      var x = PromptSet.slice();
      x[SetIndex] = json[0]; 
      setPromptSet(x)});
  }
  
  const SelectionRef = useRef(null);
  const [PromptSet, setPromptSet] = useState(null);
  const [SetIndex, setSetIndex] = useState(0);
    useEffect(() => {try {
            fetch("http://localhost:5261/api/prompt/PromptPageSet")
            .then((response) => response.json())
            .then((json) => {setPromptSet(json);});
        }
        catch(error)
        {
            console.error(error);
        }}, []);

    return (
    <>
    <NavBar />
    <div className="container">
    <div>
      <h1>PROMPT</h1>
      <div>
        <label htmlFor="promptSelection"> Prompt Set: </label>
        <select onChange={onPromptSelectionChange} id="promptSelection" ref={SelectionRef} >
          {renderPromptSetSelection()}
        </select>
      </div>
        <div className='grid-1-3'>
           {renderCards()}
        </div>     
      </div>
      <div>
        <button onClick={RandomizePrompt}>test</button>
      </div>
    </div>
    </>
  )
}