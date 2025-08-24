import { useState } from 'react'
import reactLogo from './assets/react.svg'
import viteLogo from '/vite.svg'
import './App.css'
//import Header from './Header'
import User from './User'

function App() {
  const [counter,setCounter] = useState(0);

  return (
    <>
      {/* <Header/> */}
      <User />
      <h1>Counter Val :{counter}</h1>
      <button onClick={()=>setCounter(counter+1) }my-2>Increase</button>
      <button  onClick={()=>setCounter(counter-1)} my-2>Decrease</button>

    </>
  )
}

export default App
