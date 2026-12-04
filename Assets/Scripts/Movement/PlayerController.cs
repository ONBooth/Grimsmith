using UnityEngine;
using UnityEngine.InputSystem;
using Game.UI;
using Games.UI;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerMovement _playerMovement;
    [SerializeField] private InputActionAsset _inputActionAsset;
    [SerializeField] private InputActionReference _moveAction;
    [SerializeField] private InputActionReference _jumpAction;
    [SerializeField] private InputActionReference _pauseAction;
    [SerializeField] private InputActionReference _historyAction;
    [SerializeField] private InputActionReference _glossaryAction;
    [SerializeField] private InputActionReference _mapAction;
    
    [SerializeField] private PauseMenu _pauseMenu;
    [SerializeField] private PanelManager _panelManager;

    private void Awake()
    {
        // Subscribe here (https://www.youtube.com/@ONBooth) Yes David I'm making the game \(0-0)/
        _moveAction.action.performed += OnMovePerformed;
        _moveAction.action.canceled  += OnMoveCanceled;

        _jumpAction.action.performed += OnJumpPerformed;
        _jumpAction.action.canceled  += OnJumpCanceled;

        _pauseAction.action.performed    += OnPausePerformed;
        _historyAction.action.performed  += OnHistoryPerformed;
        _glossaryAction.action.performed += OnGlossaryPerformed;
        _mapAction.action.performed      += OnMapPerformed;
    }

    private void OnDestroy()
    {
        _moveAction.action.performed -= OnMovePerformed;
        _moveAction.action.canceled  -= OnMoveCanceled;

        _jumpAction.action.performed -= OnJumpPerformed;
        _jumpAction.action.canceled  -= OnJumpCanceled;

        _pauseAction.action.performed    -= OnPausePerformed;
        _historyAction.action.performed  -= OnHistoryPerformed;
        _glossaryAction.action.performed -= OnGlossaryPerformed;
        _mapAction.action.performed      -= OnMapPerformed;
    }

    private void OnEnable()
    {
        // Enabling the asset enables every action inside it (as long as these references point into it)
        _inputActionAsset.Enable();
    }

    private void OnDisable()
    {
        _inputActionAsset.Disable();
    }

    // -------------------------- Movement

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        _playerMovement.SetMoveDirection(ctx.ReadValue<Vector2>());
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        _playerMovement.SetMoveDirection(Vector2.zero);
    }

    private void OnJumpPerformed(InputAction.CallbackContext ctx)
    {
        _playerMovement.Jump();
    }

    private void OnJumpCanceled(InputAction.CallbackContext ctx)
    {
        // no action needed yet \('*')/
    }

    // -------------------- Pause

    private void OnPausePerformed(InputAction.CallbackContext ctx)
    {
        // Call PauseMenu _pauseMenu.Toggle();
    }

    // ---------------------- Panels (PanelManager logic)

    private void OnHistoryPerformed(InputAction.CallbackContext ctx)
    {
        
    }

    private void OnGlossaryPerformed(InputAction.CallbackContext ctx)
    {
        
    }

    private void OnMapPerformed(InputAction.CallbackContext ctx)
    {
       
    }
}