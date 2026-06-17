function Card({c, h, t}:{c:string, h:string, t:string}) 
{
    console.log("AAAAAA" + c);
    return<>
        <div className={"card " + c}>
            <div className = "card-header">{h}</div>
            <div className="card-text">{t}</div>
        </div>
    </>

}

export default Card;