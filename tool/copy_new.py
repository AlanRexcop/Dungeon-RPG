import os
from pathlib import Path

CURRENT_DIR = Path(__file__).parent
DATA_FOLDER = ["bin", "obj"]
IGNORE_FILE = []
IGNORE_FOLDER = ["bin", "obj", ".git", ".vs"]
ALLOWED_EXTENSIONS = ('.cs')


def get_folder_structure(root_dir, data_folder_marker=["data"], max_data_files=3):
    """
    Generates a tree visual of folders. 
    Lists ALL files normally, UNLESS the folder path contains the `data_folder_marker`,
    in which case it caps the display to `max_data_files`.
    """
    root_dir = str(root_dir)
    folder_structure = ''
    
    for dirpath, dirnames, filenames in os.walk(root_dir):
        # Skip folders defined in IGNORE_FOLDER
        if any(ignore_folder in Path(dirpath).parts for ignore_folder in IGNORE_FOLDER):
            continue

        level = dirpath.replace(root_dir, '').count(os.sep)
        indent = '    ' * level
        folder_structure += f'{indent}{os.path.basename(dirpath)}/\n'
        subindent = '    ' * (level + 1)
        
        # Check if user-defined data folder name is anywhere in current path segments
        is_large_data_dir = any(marker in Path(dirpath).parts for marker in data_folder_marker)

        if is_large_data_dir:
            visible_files = filenames[:max_data_files]
            hidden_files_count = len(filenames) - len(visible_files)
        else:
            visible_files = filenames
            hidden_files_count = 0
        
        for filename in visible_files:
            folder_structure += f'{subindent}{filename}\n'
            
        if hidden_files_count > 0:
            folder_structure += f'{subindent}... ({hidden_files_count} more files)\n'
            
    folder_structure = f"{'='*13}\n" + "FOLDER STRUCTURE\n" + f"{'='*13}\n\n" + folder_structure
    return folder_structure


def get_concatenate_source(src_dir):
    """
    Reads all files in src_dir and writes them into one single text file
    with clear headers for each original file path.
    """
    src_dir = str(src_dir)
    combined_content = ''
    
    for root, _, files in os.walk(src_dir):
        # Ignore files inside ignored folders (bin, obj, etc.)
        if any(ignore_folder in Path(root).parts for ignore_folder in IGNORE_FOLDER):
            continue

        for file in files:
            # Match C# source files and allowed extensions
            if not file.endswith(ALLOWED_EXTENSIONS):
                continue
            if file in IGNORE_FILE:
                continue

            src_file_path = os.path.join(root, file)
            relative_path = os.path.relpath(src_file_path, src_dir)

            combined_content += f"\n{'='*13}\n"
            combined_content += f"FILE: {relative_path}\n"
            combined_content += f"{'='*13}\n\n"

            try:
                with open(src_file_path, 'r', encoding='utf-8') as infile:
                    combined_content += infile.read()
                    combined_content += "\n"
            except Exception as e:
                print(f"[Error reading file {file}: {e}]")
                combined_content += f"[Error reading file: {e}]\n"

    return combined_content


if __name__ == "__main__":
    source_folder = CURRENT_DIR.parent / ""
    combined_output = CURRENT_DIR / "combined_codebase.txt"
    
    print(f"Reading from: {source_folder}")
    
    with open(combined_output, 'w', encoding='utf-8') as outfile:
        outfile.write(get_folder_structure(source_folder, data_folder_marker=DATA_FOLDER, max_data_files=3))
        outfile.write(get_concatenate_source(source_folder))

    print(f"Successfully generated {combined_output}")