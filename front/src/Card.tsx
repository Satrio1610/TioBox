function Card({c}:{c:string}) 
{
    console.log("AAAAAA" + c);
    return<>
        <div className={"card " + c}>
            <div className = "card-header">character</div>
            <div className="card-text">pria solo</div>
        </div>
    </>

}

export default Card;