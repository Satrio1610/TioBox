import homeIcon from './assets/wrtl.png'

function NavBar() 
{
    return<>
    <div className="navBar">
        <nav>
        <ul>
            <li className="homeNav"><a href="" ><img src={homeIcon} />WRTL</a></li>
            <li><a href="">Drawing Prompt</a></li>
            <li><a href="">Gallery</a></li>
            <li><a href="">About</a></li>
        </ul>
        </nav>
    </div>
    </>;
}

export default NavBar;