import homeIcon from './assets/wrtl.png'

function NavBar() 
{
    return<>
    <div className="navBar">
        <div className='container'>
            <nav>
                <ul>
                    <li className="homeNav"><a href="" ><img src={homeIcon} />WRTL</a></li>
                    <li><a href="">Drawing Prompt</a></li>
                    <li><a href="">Gallery</a></li>
                    <li className="abtNav"><a href="">About</a></li>
                </ul>
            </nav>
        </div>
    </div>
    </>;
}

export default NavBar;