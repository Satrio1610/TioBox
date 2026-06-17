import homeIcon from './assets/wrtl.png'
import { NavLink } from 'react-router';
function NavBar() 
{
    return<>
    <div className="navBar">
        <div className='container'>
            <nav>
                <ul>
                    <li className="homeNav"><NavLink to="/"><img src={homeIcon} />WRTL</NavLink></li>
                    <li><NavLink to="/prompt">Drawing Prompt</NavLink></li>
                    <li><NavLink to="/gallery">Gallery</NavLink></li>
                    <li className="abtNav"><NavLink to="/about">About</NavLink></li>
                </ul>
            </nav>
        </div>
    </div>
    </>;
}

export default NavBar;