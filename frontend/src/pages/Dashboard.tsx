import React, { useEffect, useState } from 'react';
import api from '../api';
import { useNavigate } from 'react-router-dom';

export default function Dashboard() {
  const [projects, setProjects] = useState<any[]>([]);
  const [title, setTitle] = useState('');
  const nav = useNavigate();

  const load = async () => {
    const res = await api.get('/projects');
    setProjects(res.data);
  };

  useEffect(()=>{ load(); }, []);

  const create = async () => {
    if(!title) return;
    await api.post('/projects', { title });
    setTitle('');
    load();
  };

  const del = async (id:number) => {
    if(!confirm('Delete project?')) return;
    await api.delete(`/projects/${id}`);
    load();
  };

  return (
    <div style={{maxWidth:800, margin:'2rem auto'}}>
      <h2>Projects</h2>
      <div>
        <input placeholder="New project title" value={title} onChange={e=>setTitle(e.target.value)} />
        <button onClick={create}>Create</button>
      </div>
      <ul>
        {projects.map(p=>(
          <li key={p.id}>
            <span style={{cursor:'pointer'}} onClick={()=>nav(`/projects/${p.id}`)}>{p.title}</span>
            <button onClick={()=>del(p.id)}>Delete</button>
          </li>
        ))}
      </ul>
    </div>
  );
}
