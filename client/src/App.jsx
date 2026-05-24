import NavBar from './components/NavBar'
import Home from './pages/Home'
import About from './pages/About'
import NotFound from './pages/NotFound'
import Person from './components/person/Person'
import { Routes, Route } from "react-router";
import { Toaster } from 'react-hot-toast';

const App = () => {
  return (
    <>
    <NavBar/>

    <Routes>
      <Route index element={<Home />} />
      <Route path="about" element={<About />} />
      <Route path="Person" element={<Person />} />
      <Route path="*" element={<NotFound />} />
    </Routes>
    <Toaster/>
    </>
  )
}

export default App