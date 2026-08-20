import { useState, useEffect } from 'react';

// 1. Define the shape of our Task (matches the C# Model exactly!)
interface TaskItem {
  id: number;
  title: string;
  isCompleted: boolean;
}

function App() {
  // 2. State variables
  const [tasks, setTasks] = useState<TaskItem[]>([]);
  const [loading, setLoading] = useState<boolean>(true);
  
  // NEW: State to hold the text the user is currently typing
  const [newTaskTitle, setNewTaskTitle] = useState<string>("");

  // 3. Fetch data from the C# API when the component mounts
  useEffect(() => {
    // IMPORTANT: Change 5244 to your actual C# backend port number!
    fetch('http://localhost:5244/api/tasks')
      .then(response => response.json())
      .then(data => {
        setTasks(data);
        setLoading(false);
      })
      .catch(error => {
        console.error("Failed to fetch tasks:", error);
        setLoading(false);
      });
  }, []);

  // 4. NEW: Function to handle adding a new task
  const handleAddTask = () => {
    if (newTaskTitle.trim() === "") return; // Don't send empty tasks

    // Create the object to send to C#
    const taskToSend = {
      title: newTaskTitle,
      isCompleted: false
    };

    // Send POST request to C# API
    fetch('http://localhost:5244/api/tasks', {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json' // Tell C# we are sending JSON
      },
      body: JSON.stringify(taskToSend) // Convert JS object to JSON string
    })
    .then(response => response.json()) // C# replies with the newly created task (with its new ID!)
    .then(newTask => {
      // NEW: Add the new task to the existing list and update the screen
      setTasks([...tasks, newTask]); 
      
      // Clear the input box
      setNewTaskTitle(""); 
    })
    .catch(error => console.error("Failed to add task:", error));
  };

  // 5. Render the UI
  return (
    <div className="app-container">
      <h1>My Full-Stack Task Manager</h1>
      
      {/* NEW: Input form to add tasks */}
      <div className="add-task-form">
        <input 
          type="text" 
          placeholder="What needs to be done?" 
          value={newTaskTitle}
          onChange={(e) => setNewTaskTitle(e.target.value)} // Update state as user types
          onKeyDown={(e) => e.key === 'Enter' && handleAddTask()} // Allow pressing Enter to add
        />
        <button onClick={handleAddTask}>Add Task</button>
      </div>

      {loading ? (
        <p>Loading tasks from C# API...</p>
      ) : (
        <ul className="task-list">
          {tasks.map((task) => (
            <li key={task.id} className="task-item">
              <span className={task.isCompleted ? 'completed' : ''}>
                {task.title}
              </span>
              <span className="status">
                {task.isCompleted ? '✅ Done' : '⏳ Pending'}
              </span>
            </li>
          ))}
        </ul>
      )}
    </div>
  );
}

export default App;